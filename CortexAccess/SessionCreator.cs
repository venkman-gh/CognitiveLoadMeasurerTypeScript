//using System;
//using Newtonsoft.Json.Linq;
//using System.Collections.Generic;
//using System.Diagnostics;
//using System.Threading.Tasks;

//namespace CortexAccess
//{
//    public class SessionCreator
//    {
//        private string _sessionId;
//        private string _applicationId;
//        private SessionStatus _status;
//        private CortexClient _ctxClient;
//        private string _cortexToken;

//        //event
//        public event EventHandler<string> OnSessionCreated;
//        public event EventHandler<string> OnSessionClosed;

//        //Constructor
//        public SessionCreator()
//        {
//            _sessionId = "";
//            _applicationId = "";
//            _cortexToken = "";

//            _ctxClient = CortexClient.Instance;

//            _ctxClient.OnCreateSession += CreateSessionOk;
//            _ctxClient.OnUpdateSession += UpdateSessionOk;
//        }

//        private void CreateSessionOk(object sender, SessionEventArgs e)
//        {
//            cortexLogger.LogInfo("Session " + e.SessionId + " is created successfully.");
//            _sessionId = e.SessionId;
//            _status = e.Status;
//            _applicationId = e.ApplicationId;
//            OnSessionCreated(this, _sessionId);
//        }
//        private void UpdateSessionOk(object sender, SessionEventArgs e)
//        {
//            if (e == null)
//            {
//                cortexLogger.LogInfo("⚠️ Warning: SessionEventArgs was null in UpdateSessionOk");
//                return;
//            }

//            _status = e.Status;

//            if (_status == SessionStatus.Closed)
//            {
//                OnSessionClosed?.Invoke(this, e.SessionId);
//                _sessionId = "";
//                _cortexToken = "";
//            }
//            else if (_status == SessionStatus.Activated)
//            {
//                _sessionId = e.SessionId;
//                OnSessionCreated?.Invoke(this, _sessionId);
//            }
//        }


//        // Property
//        public string SessionId
//        {
//            get
//            {
//                return _sessionId;
//            }
//        }

//        public SessionStatus Status
//        {
//            get
//            {
//                return _status;
//            }
//        }

//        public string CortexToken
//        {
//            get
//            {
//                return _cortexToken;
//            }
//        }

//        public string ApplicationId
//        {
//            get
//            {
//                return _applicationId;
//            }
//        }

//        // Create
//        public async Task CreateAsync(string cortexToken, string headsetId, bool activeSession = false)
//        {
//            if (!string.IsNullOrEmpty(cortexToken) && !string.IsNullOrEmpty(headsetId))
//            {
//                _cortexToken = cortexToken;
//                string status = activeSession ? "active" : "open";

//                cortexLogger.LogInfo("🧼 Cleaning up existing sessions for headsetId " + headsetId);
//                bool cleaned = await _ctxClient.EnsureCleanSessionAsync(cortexToken, headsetId);
//                if (cleaned)
//                {
//                    cortexLogger.LogInfo("✅ Cleaned up previous session (if any). Creating new session.");
//                }

//                _ctxClient.CreateSession(_cortexToken, headsetId, status);
//            }
//            else
//            {
//                cortexLogger.LogInfo("⚠️ CreateSession: Invalid parameters");
//            }
//        }


//        // Close Session
//        public void CloseSession()
//        {
//            if (!String.IsNullOrEmpty(SessionId))
//            {
//                _ctxClient.UpdateSession(_cortexToken, _sessionId, "close");
//            }
//        }

//        // ... other code ...

//        public void StartRecord(string cortexToken, string title,
//                                JToken description = null, JToken subjectName = null, List<string> tags = null)
//        {
//            if (!String.IsNullOrEmpty(_sessionId))
//            {
//                _ctxClient.CreateRecord(cortexToken, _sessionId, title, description, subjectName, tags);
//            }
//            else
//            {
//                cortexLogger.LogInfo("StartRecord: invalid sessionId.");
//            }
//        }

//        /// <summary>
//        /// Stop a record that was previously started by createRecord
//        /// </summary>
//        public void StopRecord(string cortexToken)
//        {
//            if (!String.IsNullOrEmpty(_sessionId))
//            {
//                _ctxClient.StopRecord(cortexToken, _sessionId);
//            }
//            else
//            {
//                cortexLogger.LogInfo("StopRecord: invalid sessionId.");
//            }
//        }

//        /// <summary>
//        /// Update a record.
//        /// </summary>
//        public void UpdateRecord(string cortexToken, string recordId,
//                                string description = null, List<string> tags = null)
//        {
//            if (!String.IsNullOrEmpty(_sessionId))
//            {
//                _ctxClient.UpdateRecord(cortexToken, recordId, description, tags);
//            }
//            else
//            {
//                cortexLogger.LogInfo("UpdateRecord: invalid sessionId.");
//            }
//        }
//    }
//}
