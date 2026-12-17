[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$Frames,
    [Parameter(Mandatory=$true)][string]$Destination
)
# Run once for each completed -recordSettlement or -recordWorkshop take.
# Requires ffmpeg with libass, libx264, ffprobe, Georgia and Segoe UI.
$ErrorActionPreference = 'Stop'
$take = (Resolve-Path -LiteralPath $Frames).Path
$out = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Destination)
if ([IO.Path]::GetExtension($out) -ne '.mp4' -or (Test-Path -LiteralPath $out)) {
    throw "Choose a new .mp4 output path"
}
$cuts = @(Import-Csv -LiteralPath (Join-Path $take 'Timeline.tsv') -Encoding UTF8 -Delimiter "`t")
if ($cuts.Count -lt 2 -or $cuts[-1].section -ne 'End' -or [int]$cuts[0].frame -ne 0) {
    throw 'Incomplete camera take'
}
$length = [int]$cuts[-1].frame
if (@(Get-ChildItem -LiteralPath $take -Filter '*.jpg' -File).Count -ne $length) {
    throw 'Unexpected number of camera frames'
}
for ($n=0; $n -lt $length; ++$n) {
    if (![IO.File]::Exists((Join-Path $take ('{0:D5}.jpg' -f $n)))) {throw "Missing frame $n"}
}
function Get-FrameTime([int]$frame) {
    $cs = [int][math]::Floor(100.0 * $frame / 30)
    $time = [timespan]::FromMilliseconds($cs * 10)
    $time.ToString('h\:mm\:ss\.ff',[cultureinfo]::InvariantCulture)
}
$header = @'
[Script Info]
ScriptType: v4.00+
PlayResX: 1920
PlayResY: 1080
ScaledBorderAndShadow: yes
WrapStyle: 2

[V4+ Styles]
Format: Name, Fontname, Fontsize, PrimaryColour, SecondaryColour, OutlineColour, BackColour, Bold, Italic, Underline, StrikeOut, ScaleX, ScaleY, Spacing, Angle, BorderStyle, Outline, Shadow, Alignment, MarginL, MarginR, MarginV, Encoding
Style: Chapter,Georgia,38,&H008AD5FA,&H008AD5FA,&H00170E08,&H60170E08,-1,0,0,0,100,100,2,0,1,0,1,4,0,0,0,1
Style: Subject,Segoe UI Semibold,35,&H00E8F3F7,&H00E8F3F7,&H00170E08,&H60170E08,0,0,0,0,100,100,0,0,1,0,1,6,0,0,0,1

[Events]
Format: Layer, Start, End, Style, Name, MarginL, MarginR, MarginV, Effect, Text
'@
$events = @($header)
for ($i=0; $i -lt $cuts.Count-1; ++$i) {
    $cue = $cuts[$i]
    if ([int]$cue.frame -ge [int]$cuts[$i+1].frame -or ($cue.section+$cue.detail) -match '[\\{}]') {
        throw "Invalid timeline cue $i"
    }
    $start = Get-FrameTime $cue.frame
    $finish = Get-FrameTime $cuts[$i+1].frame
    $events += "Dialogue: 0,$start,$finish,Chapter,,0,0,0,,{\pos(48,1031)}$($cue.section)"
    $events += "Dialogue: 0,$start,$finish,Subject,,0,0,0,,{\pos(1872,1031)}$($cue.detail)"
}
[IO.File]::WriteAllLines((Join-Path $take 'Cards.ass'),[string[]]$events,[Text.UTF8Encoding]::new($false))
$strip = 'drawbox=x=0:y=ih-96:w=iw:h=96:color=0x0b1927@0.94:t=fill,drawbox=x=0:y=ih-96:w=iw:h=2:color=0xD4A95E@0.92:t=fill,ass=Cards.ass,scale=out_color_matrix=bt709:out_range=tv'
Push-Location -LiteralPath $take
try {
    ffmpeg.exe -hide_banner -v error -nostdin -n -framerate 30 -start_number 0 -i '%05d.jpg' -vf $strip -c:v libx264 -threads 6 -preset medium -crf 17 -pix_fmt yuv420p -colorspace bt709 -color_primaries bt709 -color_trc bt709 -movflags +faststart -an $out
    if ($LASTEXITCODE -ne 0) {throw 'Encoding failed'}
    $info = ffprobe.exe -loglevel error -count_frames -select_streams v:0 -show_entries stream=codec_name,width,height,avg_frame_rate,nb_read_frames -of json $out | ConvertFrom-Json
    $video = $info.streams[0]
    if ($LASTEXITCODE -ne 0 -or $video.codec_name -ne 'h264' -or $video.width -ne 1920 -or $video.height -ne 1080 -or $video.avg_frame_rate -ne '30/1' -or [int]$video.nb_read_frames -ne $length) {
        throw 'Decoded frames differ from recording'
    }
    $video
    Get-FileHash -Algorithm SHA256 -LiteralPath $out | Select-Object Hash,Path
}
finally {Pop-Location}
