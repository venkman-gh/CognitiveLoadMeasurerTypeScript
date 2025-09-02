using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace CortexAccess
{
    public class Training
    {

        private CortexClient _ctxClient;
        private string _profileName; // must not existed
        private string _cortexToken;
        private string _sessionId;
        private string _detection;
        private bool _isProfileLoaded;
        private string _headsetId; // Id of current headset
        private List<string> _availActions; // available actions

        private HeadsetFinder _headsetFinder;
        private Authorizer _authorizer;
     //   private SessionCreator _sessionCreator;
        private List<string> _profileLists;
        private string _wantedHeadsetId;
        private bool _isActiveSession = false; 
        private readonly ICortexLogger cortexLogger;


        // event
        public event EventHandler<string> OnProfileLoaded;
        public event EventHandler<bool> OnUnProfileLoaded;
        public event EventHandler<bool> OnTrainingSucceeded;
        public event EventHandler<bool> OnReadyForTraning;

        //Constructor
        public Training(ICortexLogger cortexLogger)
        {
            _authorizer = new Authorizer(cortexLogger);
            _headsetFinder = new HeadsetFinder(cortexLogger);
            //_sessionCreator = new SessionCreator();
            _cortexToken = "";
            _sessionId = "";
            _isProfileLoaded = false;
            _availActions = new List<string>();
            _profileLists = new List<string>();

            // Event register
            _ctxClient = CortexClient.Instance;
            _ctxClient.OnErrorMsgReceived += MessageErrorReceived;
            _ctxClient.OnGetDetectionInfo += GetDetectionOk;
            _ctxClient.OnStreamDataReceived += StreamDataReceived;
            _ctxClient.OnSubscribeData += SubscribeDataOK;
            _ctxClient.OnCreateProfile += ProfileCreatedOK;
            _ctxClient.OnLoadProfile += ProfileLoadedOK;
            _ctxClient.OnSaveProfile += ProfileSavedOK;
            _ctxClient.OnUnloadProfile += ProfileUnloadedOK;
            _ctxClient.OnTraining += TrainingOK;
            _ctxClient.OnQueryProfile += QueryProfileOK;
            _ctxClient.SessionClosedNotify += SessionClosedOK;

            _authorizer.OnAuthorized += AuthorizedOK;
            _headsetFinder.OnHeadsetConnected += HeadsetConnectedOK;
            this.cortexLogger=cortexLogger;
            // _sessionCreator.OnSessionCreated += SessionCreatedOk;
            //_sessionCreator.OnSessionClosed += SessionClosedOK;
        }

        private void SessionClosedOK(object sender, string sessionId)
        {
            cortexLogger.LogInfo("Session " + sessionId + " has closed");
            if (sessionId == _sessionId)
            {
                cortexLogger.LogInfo("The Session " + sessionId + " has closed successfully.");
                _sessionId = "";
                _headsetFinder.HasHeadsetConnected = false;
            }
        }

        private void ProfileUnloadedOK(object sender, bool e)
        {
            OnUnProfileLoaded(this, true);
        }

        private void QueryProfileOK(object sender, JArray profiles)
        {
            cortexLogger.LogInfo("QueryProfileOK" + profiles);
            foreach (JObject ele in profiles)
            {
                string name = (string)ele["name"];
                _profileLists.Add(name);
            }
            if (!_headsetFinder.IsHeadsetScanning)
            {
                // Start scanning headset. It will call one time whole program.
                // If you want re-scan, please check IsHeadsetScanning and call ScanHeadsets() again
                _headsetFinder.ScanHeadsets();
            }
            // find headset
            _headsetFinder.FindHeadset(_wantedHeadsetId);
        }

        private void ProfileSavedOK(object sender, string profileName)
        {
            cortexLogger.LogInfo("The profile " + profileName + " is saved successfully");
        }

        private void StreamDataReceived(object sender, StreamDataEventArgs e)
        {
            
            if (e.StreamName == "sys")
            {
                List<string> data = e.Data.ToObject<List<string>>();
                JArray dataEvent = e.Data;
                string detection = dataEvent[0].ToString();
                string eventType = dataEvent[1].ToString();
                if (detection == "mentalCommand")
                {
                    if (eventType == "MC_Started")
                    {
                        cortexLogger.LogInfo("Start training...");
                    }
                    else if (eventType == "MC_Succeeded")
                    {
                        OnTrainingSucceeded(this, true);
                    }
                    else if (eventType == "MC_Completed" ||
                             eventType == "MC_Rejected" ||
                             eventType == "MC_DataErased" ||
                             eventType == "MC_Reset")
                    {
                        _ctxClient.SetupProfile(_cortexToken, _profileName, "save", _headsetId);
                    }

                }
                else if (detection == "facialExpression")
                {
                    if (eventType == "FE_Started")
                    {
                        cortexLogger.LogInfo("Start training...");
                    }
                    else if (eventType == "FE_Succeeded")
                    {
                        OnTrainingSucceeded(this, true);
                    }
                    else if (eventType == "FE_Completed" ||
                             eventType == "FE_Rejected" ||
                             eventType == "FE_DataErased" ||
                             eventType == "FE_Reset")
                    {
                        _ctxClient.SetupProfile(_cortexToken, _profileName, "save", _headsetId);
                    }

                }
            }
        }

        private void TrainingOK(object sender, JObject e)
        {
            cortexLogger.LogInfo("TrainingOK: " + e);
        }

        private void ProfileLoadedOK(object sender, string profileName)
        {
            _profileName = profileName;
            _isProfileLoaded = true;
            OnProfileLoaded(this, profileName);
        }

        private void ProfileCreatedOK(object sender, string profileName)
        {
            cortexLogger.LogInfo("The profile " + profileName + " is created successfully. Please load the profile to use");
            if (!_profileLists.Contains(profileName))
                _profileLists.Add(profileName);
        }

        private void SubscribeDataOK(object sender, MultipleResultEventArgs e)
        {
            bool found = false;
            Dictionary<string, JArray> header = new Dictionary<string, JArray>();
            foreach (JObject ele in e.SuccessList)
            {
                string streamName = (string)ele["streamName"];
                if (streamName == "sys")
                {
                    found = true;
                    cortexLogger.LogInfo(ele.ToString());
                }
            }
            if (found)
            {
                // Ready for training
                OnReadyForTraning(this, true);
            }
            else
            {
                cortexLogger.LogInfo("Can not subscribe training event");
            }
        }

        private void GetDetectionOk(object sender, JObject rsp)
        {
            cortexLogger.LogInfo("GetDetectionInfoOK: " + rsp);

            _availActions = rsp["actions"].ToObject<List<string>>();

            // query profiles
            _ctxClient.QueryProfile(_cortexToken);
        }

        private void SessionCreatedOk(object sender, string sessionId)
        {
            // subscribe
            _sessionId = sessionId;
            // Subscribe sys
            List<string> stream = new List<string>() { "sys"};
            _ctxClient.Subscribe(_cortexToken, _sessionId, stream);
        }


        private void HeadsetConnectedOK(object sender, string headsetId)
        {
            cortexLogger.LogInfo("HeadsetConnectedOK " + headsetId);

            // Fire and forget async call to avoid blocking the event thread
            _ = HandleHeadsetConnectedAsync(headsetId);
        }

        private async Task HandleHeadsetConnectedAsync(string headsetId)
        {
            try
            {
                await Task.Delay(1500); // Let the headset get ready
             //   await _sessionCreator.CreateAsync(_cortexToken, headsetId, _isActiveSession);
            }
            catch (Exception ex)
            {
                cortexLogger.LogFatal($"❌ Failed to create session: {ex.Message}");
                // Optionally notify the UI
            }
        }


        private void AuthorizedOK(object sender, string cortexToken)
        {
            if (!String.IsNullOrEmpty(cortexToken))
            {
                _cortexToken = cortexToken;
                // Get detection info
                _ctxClient.GetDetectionInfo(_detection);
            }
        }

        private void MessageErrorReceived(object sender, ErrorMsgEventArgs e)
        {
            cortexLogger.LogInfo("MessageErrorReceived :code " + e.Code + " message " + e.MessageError);
        }

        public void Start(string detection, string wantedHeadsetId = "")
        {
            if (detection == "mentalCommand" ||
                detection == "facialExpression")
            {
                _wantedHeadsetId = wantedHeadsetId;
                _detection = detection;
                _authorizer.Start();
            }
            else
            {
                cortexLogger.LogError("Unsupported detection. Only mentalCommand or facialExpression supported.");
            } 
        }

        public void DoTraining(string action, string status)
        {
            cortexLogger.LogInfo(status + " " + action + " training.");
            if (!_isProfileLoaded)
            {
                cortexLogger.LogInfo("The profile for training have not still be loaded. Please wait");
                return;
            }
            if (_availActions.Contains(action))
            {
                //Do training
                _ctxClient.Training(_cortexToken, _sessionId, status, _detection, action);
            }
            else
            {
                cortexLogger.LogError("Can not train the action " + action + ". Available actions: " + _availActions);
            }
        }

        public void CreateProfile(string profileName)
        {
            if (_profileLists.Contains(profileName))
            {
                cortexLogger.LogInfo("The profile has name " + profileName + " has existed. Please use other name");
                return;
            }
            _ctxClient.SetupProfile(_cortexToken, profileName, "create", _headsetId);
        }

        public void LoadProfile(string profileName)
        {
            if (_profileLists.Contains(profileName))
                _ctxClient.SetupProfile(_cortexToken, profileName, "load", _headsetId);
            else
                cortexLogger.LogError("The profile can not be loaded. The name " + profileName + " has not existed.");
        }

        public void UnLoadProfile(string profileName)
        {
            if (_profileLists.Contains(profileName))
                _ctxClient.SetupProfile(_cortexToken, profileName, "unload", _headsetId);
            else
                cortexLogger.LogError("The profile can not be unloaded. The name " + profileName + " has not existed.");
        }

        public void CloseSession()
        {
            //_sessionCreator.CloseSession();
        }

      


    }
}
