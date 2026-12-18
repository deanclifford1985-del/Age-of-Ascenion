using Ascension.Settlers;
using UnityEngine;
using UnityEngine.InputSystem;
using static Ascension.CrownCanvas;

namespace Ascension
{
    public partial class Survey
    {
        const int Jade = 0x96e9bd, Quiet = 0x183344, Rule = 0x395262, Alert = 0xffbc87;
        // The disposable input trial supplies its own local preference namespace.
        string preferencePrefix="Crownmere.HUD.";
        string ScaleKey=>preferencePrefix+"Scale";
        string FacesKey=>preferencePrefix+"OriginalPortraits";
        static readonly int[] Sizes={85,90,100,110};
        static readonly string[] Faces={"Ada","Bram","Cora","Edric","Linn"};
        static readonly string[] Tools={"Camp","Lumber","Food","Builder","Scout"};
        static readonly Job[] Trades={Job.Idle,Job.Builder,Job.Harvester,Job.Miner,Job.Lumber,Job.Scout,Job.Artisan};
        void TradeIcon(Rect r,Job job,int border=Brass)
        {
            if(job==Job.Harvester)hud.Badge(r,"Food",border);
            else if(job==Job.Artisan)hud.ModelBadge(r,Facility.Blacksmith,border,Village.nation);
            else if(job is Job.Farmer or Job.Miner)hud.WorkBadge(r,job==Job.Farmer,border);
            else hud.Badge(r,(uint)job<Tools.Length?Tools[(int)job]:"Career",border);
        }
        enum Sheet { Closed, Career, OrdersLog, Training, Roster, Menu, Details, Discovery, ScoutLog, Camp, Promotion, Armory, FieldList, FieldDetails, FieldOrders, FieldResults }
        Sheet sheet;
        CrownCanvas hud;
        int projectIndex, confirmProject=-1, scalePercent, listStart, visibleRows, careerTab, historyPage;
        int returnSpeed=1, journalPage;
        string confirmation="";
        float confirmUntil;
        bool rosterFolded, buildOpen, originalFaces, mapDrag, scrollDrag;
        Rect hudMap, hudList, hudScroll;
        int listLimit;
        Decision shownDecision;
        float HudW=>hud.W;
        float HudH=>hud.H;
        bool Modal => sheet!=Sheet.Closed;
        bool HasPerson => living.Selected is { bio: { dead:false } };
        static Rect R(float x,float y,float w,float h)=>new Rect(x,y,w,h);

        void ResetPanels()
        {
            ClearReportViews();
            living.ReportOpen=false;
            ClearPromotion();
            reportFrame=-1;
            seenSurveyNote=Village.surveyNote;
            seenIntake=Village.arrivalNote;
            homeTag=Rect.zero;
            ResetCommandInput();
            ClearStacks();
            logPage=0;
            projectIndex=Village.projects.Count-1;
            roster.Clear();
            ranking.trade=Job.Idle;
            methodPicker=false;
            listStart=rosterPage=historyPage=journalPage=careerTab=0;
            picker=-1;
            sheet=Sheet.Closed;
            buildOpen=Village.wagon;
            clearFirst=showSites=false;
            blueprint=Facility.LumberShed;
            ResetArmory();
            rosterFolded=mapDrag=scrollDrag=false;
            shownDecision=null;
            returnSpeed=1;
            ClearConfirmation();
            hud?.Hide();
        }

        void ClearConfirmation(){confirmation="";confirmProject=-1;confirmUntil=0;}
        bool Confirm(string name)
        {
            bool ready=confirmation==name && Time.unscaledTime<confirmUntil;
            ClearConfirmation();
            if(!ready){confirmation=name;confirmUntil=Time.unscaledTime+6;}
            return ready;
        }

        void OpenSheet(Sheet value)
        {
            if(sheet==Sheet.Promotion && value!=Sheet.Promotion)ClearPromotion();
            sheet=value;
            living.FieldPause=Field!=null && Modal;
            selecting=false;
            aiming=Aim.None;
            picker=-1;
            journalPage=historyPage=careerTab=0;
            buildOpen=mapDrag=scrollDrag=false;
            if(living.Placing)living.TogglePlacement();
            shownDecision=null;
            ClearConfirmation();
            hud?.ClearInput();
        }

        void CancelPanel()
        {
            if(ReportActive){DeferReport();return;}
            if(selecting || aiming!=Aim.None){selecting=false;aiming=Aim.None;return;}
            if(sheet==Sheet.Promotion){CancelPromotion();return;}
            if(confirmation!="" || confirmProject>=0){ClearConfirmation();return;}
            if(picker>=0){picker=-1;hud?.ClearInput();return;}
            if(Modal){OpenSheet(Sheet.Closed);return;}
            if(living.Placing){living.TogglePlacement();return;}
            if(methodPicker){methodPicker=false;return;}
            if(buildOpen){buildOpen=false;return;}
            if(hud!=null && hud.focus!=""){hud.ClearInput();return;}
            ClearSelection();
        }
        void ClearSelection()
        {
            follow=false;
            selecting=false;
            aiming=Aim.None;
            living.ClearSelection();
            hud?.ClearInput();
        }

        void InspectPerson(int id,string via)
        {
            if(Village.Find(id) is not {bio:{dead:false}})return;
            living.Select(id);
            ranking.Refresh(Village);
            int index=ranking.IndexOf(id);
            int count=Mathf.Max(1,visibleRows);
            listStart=Mathf.Clamp(listStart,index-count+1,index);
            living.Review?.Inspect(Village,id,via);
            OpenSheet(Sheet.Closed);
        }

        void Preferences()
        {
            if(scalePercent!=0)return;
            int value=PlayerPrefs.GetInt(ScaleKey,90);
            scalePercent=System.Array.IndexOf(Sizes,value)>=0?value:90;
            originalFaces=PlayerPrefs.GetInt(FacesKey)==1;
        }
        void ApplySetting(string key,int value)
        {
            PlayerPrefs.SetInt(key,value);
            PlayerPrefs.Save();
        }
        void PauseGame()
        {
            if(living.Rate==0)living.SetRate(returnSpeed);
            else {returnSpeed=living.Rate;living.SetRate(0);}
        }

        // One input router owns the click from press to release. Capturing the
        // semantic ID protects re-sorting rows, closing panels and people moving
        // beneath a button. A drag must start on unclaimed game ground.
        static Vector2 TopLeft(Mouse m)
        {
            if(m==null)return new Vector2(-200,-200);
            var p=m.position.ReadValue();
            return new Vector2(p.x,Screen.height-p.y);
        }
        bool HudInput(Keyboard k,Mouse mouse)
        {
            if(reportFrame==Time.frameCount || promotionFrame==Time.frameCount)return true;
            if(hud==null || !hud.Visible || hidePanels)
            {
                if(living.Placing && k!=null && k.escapeKey.wasPressedThisFrame)living.TogglePlacement();
                return false;
            }
            var point=TopLeft(mouse);
            if(mouse!=null && mouse.delta.ReadValue().sqrMagnitude>1)hud.focus="";
            var q=point/hud.U;
            bool blocked=hud.Blocks(point)||Modal;
            if(k!=null)
            {
                if(k.escapeKey.wasPressedThisFrame){CancelPanel();return true;}
                if(Field!=null && !Modal && FieldKeys(k))return true;
                if(Field==null && k.iKey.wasPressedThisFrame && Village.founded && (!Modal || sheet==Sheet.Armory))
                {
                    if(Modal)OpenSheet(Sheet.Closed);else OpenArmory();
                    return true;
                }
                if(!Modal && !living.Placing && SelectionKeys(k))return true;
                if(Field==null && !ReportActive && sheet!=Sheet.Promotion && k.f3Key.wasPressedThisFrame)
                {
                    OpenSheet(sheet==Sheet.Details ? Sheet.Closed : Sheet.Details);
                    return true;
                }
                if(k.tabKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame ||
                    k.rightArrowKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame || k.leftArrowKey.wasPressedThisFrame)
                {
                    hud.Cycle(k.shiftKey.isPressed || k.upArrowKey.wasPressedThisFrame || k.leftArrowKey.wasPressedThisFrame ? -1 : 1);
                    return true;
                }
                if(hud.focus!="" && (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame))
                {
                    string key=hud.focus;
                    if(hud.Find(key).key!=null)HudCommand(key);
                    return true;
                }
                if(!Modal && !rosterFolded && listLimit>0)
                {
                    if(k.pageDownKey.wasPressedThisFrame)listStart=Mathf.Min(listStart+visibleRows,listLimit);
                    if(k.pageUpKey.wasPressedThisFrame)listStart=Mathf.Max(0,listStart-visibleRows);
                }
            }
            if(mouse==null)return blocked;
            if(mouse.rightButton.wasPressedThisFrame)
            {
                if(ReportActive)return true;
                selecting=false;
                if(Modal || living.Placing){CancelPanel();return true;}
                if(!blocked || hudMap.Contains(q))
                {
                    int cell=SurveyPoint(q);
                    IssueAt(q,cell,k?.shiftKey.isPressed==true);
                }
                return true;
            }
            float wheel=mouse.scroll.ReadValue().y;
            if(wheel!=0 && !Modal && !rosterFolded && hudList.Contains(q))
                listStart=Mathf.Clamp(listStart+(wheel>0?-1:1),0,listLimit);
            if(mouse.leftButton.wasPressedThisFrame)
            {
                hud.focus="";
                hud.pressed=hud.At(point);
                mapDrag=!Modal && hudMap.Contains(q);
                scrollDrag=!Modal && !rosterFolded && listLimit>0 && hudScroll.Contains(q);
                if(!Modal && aiming!=Aim.None && (!blocked || mapDrag))
                {
                    mapDrag=scrollDrag=false;
                    hud.pressed="";
                    IssueAt(q,SurveyPoint(q),k?.shiftKey.isPressed==true);
                }
                else if(!blocked)
                {
                    if(buildOpen){buildOpen=false;ClearConfirmation();}
                    else if(living.Placing)WorldPress(point);
                    else {selecting=true;anchor=point;}
                }
                else if(Modal && !ReportActive && !dialogBounds.Contains(q))CancelPanel();
            }
            if((mouse.leftButton.isPressed || mouse.leftButton.wasPressedThisFrame) && !Modal)
            {
                if(mapDrag && hudMap.Contains(q))PanChart((q-hudMap.position)/hudMap.width);
                if(scrollDrag)listStart=Mathf.RoundToInt(Mathf.InverseLerp(hudScroll.y,hudScroll.yMax,q.y)*listLimit);
            }
            if(mouse.leftButton.wasReleasedThisFrame || !mouse.leftButton.isPressed)
            {
                if(selecting)
                {
                    selecting=false;
                    if(mouse.leftButton.wasReleasedThisFrame && !Modal)
                    {
                        if((point-anchor).sqrMagnitude>=36)PickBox(point,k?.shiftKey.isPressed==true);
                        else if(!blocked)WorldPress(point);
                    }
                    return true;
                }
                string pressed=hud.pressed;
                hud.pressed="";
                mapDrag=scrollDrag=false;
                if(pressed!="" && mouse.leftButton.wasReleasedThisFrame && hud.At(point)==pressed)
                    HudCommand(pressed);
            }
            return blocked || selecting || mapDrag || scrollDrag || hud.pressed!="";
        }

        void HudCommand(string key)
        {
            if(Field!=null){FieldCommand(key);return;}
            if(sheet==Sheet.Promotion)
            {
                if(promotionFrame!=Time.frameCount)
                {
                    if(key=="CancelPromotion")CancelPromotion();
                    if(key=="BeginTraining")SubmitPromotion();
                }
                return;
            }
            if(ReportActive && (reportFrame==Time.frameCount ||
                key!="Later" && key!="Choose/0" && key!="Choose/1" &&
                key!="ChangeChoice/-1" && key!="ChangeChoice/1"))return;
            if(key!="Load" && key!="Reset" && key!="CancelProject" &&
                key!="Upgrade" && key!="CancelUpgrade")ClearConfirmation();
            if(!Modal && CommandButton(key))return;
            switch(key)
            {
                case "CrownCrossing":living.EnterField(Nation.Crown);break;
                case "GroveCrossing":living.EnterField(Nation.Grove);break;
                case "LoadBattle":living.LoadField();break;
                case "Armory":OpenArmory();break;
                case "Gear":OpenArmory(HasPerson?living.Selected.Id:0);break;
                case "Menu":OpenSheet(Sheet.Menu);break;
                case "Close":OpenSheet(Sheet.Closed);break;
                case "Pause":PauseGame();break;
                case "Save":living.SaveGame();break;
                case "Load":if(Confirm("Load"))living.LoadGame();break;
                case "Reset":if(Confirm("Reset"))living.ResetSettlement();break;
                case "Portraits":
                    originalFaces=!originalFaces;
                    ApplySetting(FacesKey,originalFaces?1:0);
                    break;
                case "Fold":rosterFolded=!rosterFolded;methodPicker=false;break;
                case "Methods":methodPicker=!methodPicker;listStart=0;break;
                case "Compare":OpenSheet(Sheet.Roster);break;
                case "Log":case "Trace":
                    diagnosticLog=key=="Trace";
                    OpenSheet(Sheet.OrdersLog);
                    break;
                case "Training":if(HasPerson && Village.founded)OpenSheet(Sheet.Training);break;
                case "ServiceHistory":
                    if(HasPerson && living.Selected.Military)
                    {
                        var p=living.Selected;
                        if(p.bio.InheritanceApplied)ShowPromotion(p,p.bio.graduation.course,false,true);
                        else {OpenSheet(Sheet.Career);careerTab=1;}
                    }
                    break;
                case "Career":if(HasPerson)OpenSheet(Sheet.Career);break;
                case "Details":OpenSheet(Sheet.Details);break;
                case "Home":FocusHome();break;
                case "Camp":InspectCamp();break;
                case "Recruit":case "RecruitFive":case "AutoRecruit":ChangeAdmission(key);break;
                case "Upgrade":RequestUpgrade(false);break;
                case "CancelUpgrade":RequestUpgrade(true);break;
                case "Follow":if(follow)follow=false;else FollowSelected();break;
                case "Deselect":ClearSelection();break;
                case "Discovery":if(Village.choices.Count>0)ShowDecision(Village.NextReport??Village.choices[0]);break;
                case "Offer":
                    foreach(var p in Village.people)if(p.bio.offer!=Hero.None && !p.bio.dead)
                    { InspectPerson(p.Id,"nomination");OpenSheet(Sheet.Career);careerTab=2;break; }
                    break;
                default:
                    int split=key.IndexOf('/');
                    int n=split>0?int.Parse(key.Substring(split+1),System.Globalization.CultureInfo.InvariantCulture):0;
                    string verb=split>0?key.Substring(0,split):key;
                    if(sheet==Sheet.Armory){ArmoryCommand(verb,n);return;}
                    if(ScoutAction(verb,n))return;
                    switch(verb)
                    {
                        case "CancelRecruit":case "Reserve":ChangeAdmission(verb,n);break;
                        case "Speed":living.SetRate(n);returnSpeed=n;break;
                        case "Scale":
                            if(System.Array.IndexOf(Sizes,n)>=0){scalePercent=n;ApplySetting(ScaleKey,n);}
                            break;
                        case "Person":PickResident(n,"roster");break;
                        case "Rank":SortResidents((Job)n);break;
                        case "Role":if(HasPerson && Village.founded)living.Assign((Job)n);break;
                        case "Mining":if(HasPerson)Village.Prefer(living.SelectedId,(Mining)n);break;
                        default:
                            if(sheet==Sheet.Roster)CompareCommand(verb,n);
                            else if(sheet==Sheet.Career || sheet==Sheet.Training)CareerCommand(verb,n);
                            else PanelCommand(verb,n);
                            break;
                    }
                    break;
            }
        }

        void DrawSettlement()
        {
            if(Field!=null){FieldCanvas();return;}
            SyncReports();
            SyncPromotion();
            CollectReportViews();
            if(hidePanels){hud?.Hide();return;}
            Preferences();
            hud??=new CrownCanvas(transform);
            if(!HasPerson && (sheet==Sheet.Career || sheet==Sheet.Training))OpenSheet(Sheet.Closed);
            if(Time.unscaledTime>=confirmUntil)ClearConfirmation();
            hud.Begin(scalePercent,TopLeft(Mouse.current));
            hud.allowInput=!Modal;
            if(!Modal){DrawInstructions(false);DrawOrders(false);}
            HeaderUI();
            RosterUI();
            MapUI();
            if(HasPerson)DockUI();
            ProjectUI();
            NewsUI();
            if(Modal)
            {
                hud.allowInput=true;
                hud.modalStart=hud.controls.Count;
                hud.Fill(R(0,0,HudW,HudH),0x020b17,.58f);
                MiddleUI();
            }
            else WorldUI();
            HudHint();
            hud.End();
        }

    }
}
