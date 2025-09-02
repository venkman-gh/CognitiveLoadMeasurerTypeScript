using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using System.Timers;
using System.Diagnostics;
using System.Threading.Tasks;

namespace CortexAccess
{
    public class HeadsetFinder
    {
        private CortexClient _ctxClient;
        private string _wantedHeadsetId; // headset id of wanted headset device
        private Timer _aTimer;

        private bool _hasHeadsetConnected;
        private bool _isHeadsetScanning = false;
        private bool _isAutoConnect = true; // set to false if you don't want to connect automatically to a headset

        // Event
        public event EventHandler<string> OnHeadsetConnected;
        public event EventHandler<bool> OnHeadsetDisConnected;

        public bool IsHeadsetScanning { get => _isHeadsetScanning; }
        public bool HasHeadsetConnected { get => _hasHeadsetConnected; set => _hasHeadsetConnected = value; }
        private string _connectedHeadsetId = string.Empty;
        private readonly ICortexLogger cortexLogger;

        public string ConnectedHeadsetId => _connectedHeadsetId;
        public bool IsAutoConnect { get => _isAutoConnect; set => _isAutoConnect = value; }

        public HeadsetFinder(ICortexLogger cortexLogger)
        {
            _ctxClient = CortexClient.Instance;
            _wantedHeadsetId = "";
            _hasHeadsetConnected = false;
            _ctxClient.OnQueryHeadset += QueryHeadsetOK;
            _ctxClient.HeadsetConnectNotify += OnHeadsetConnectNotify;
            _ctxClient.HeadsetScanFinished += OnHeadsetScanFinished;
            this.cortexLogger=cortexLogger;
        }

        public void FindHeadset(string wantedHeadsetId = "")
        {
            cortexLogger.LogInfo($"FindHeadset called. Already connected: {_hasHeadsetConnected}");

            if (_hasHeadsetConnected)
            {
                cortexLogger.LogInfo("Headset is already connected.");
                return;
            }

            _wantedHeadsetId = wantedHeadsetId;

            cortexLogger.LogInfo("Scanning for headsets...");
            ScanHeadsets();

            SetTimer(); // set timer for query headset

            cortexLogger.LogInfo("Querying for headsets...");
            _ctxClient.QueryHeadsets(wantedHeadsetId);
        }


        /// <summary>
        /// ScanHeadsets to trigger scan headsets from Cortex
        /// </summary>
        public void ScanHeadsets()
        {
            cortexLogger.LogInfo("Start scanning headset.");
            _isHeadsetScanning = true;
            _ctxClient.ControlDevice("refresh", "", new JObject());
        }

        public void ScanAndFindHeadset()
        {
            cortexLogger.LogInfo("Scanning for headsets...");
            ScanHeadsets();

            Task.Delay(3000).ContinueWith(_ =>
            {
                cortexLogger.LogInfo("Querying for headsets...");
                FindHeadset();
            });
        }


        private void OnHeadsetScanFinished(object sender, string message)
        {
            _isHeadsetScanning = false;
            cortexLogger.LogInfo(message);
        }

        private void OnHeadsetConnectNotify(object sender, HeadsetConnectEventArgs e)
        {
            string headsetId = e.HeadsetId;
            cortexLogger.LogInfo("OnHeadsetConnectNotify headsetId:" + headsetId + " _wantedHeadsetId:" + _wantedHeadsetId + " isSuccess " + e.IsSuccess);
            if (headsetId == _wantedHeadsetId)
            {
                if (e.IsSuccess)
                {
                    _connectedHeadsetId = _wantedHeadsetId;
                    _hasHeadsetConnected = true;
                    OnHeadsetConnected?.Invoke(this, _connectedHeadsetId);
                }
                else
                {
                    _hasHeadsetConnected = false;
                    cortexLogger.LogError("Connect the headset " + headsetId + " unsuccessfully. Message : " + e.Message);
                }
            }
        }

        private void QueryHeadsetOK(object sender, List<Headset> headsets)
        {
            cortexLogger.LogInfo($"QueryHeadsetOK called. Found {headsets.Count} headsets.");

            if (headsets.Count == 0)
            {
                cortexLogger.LogError("No headset found.");
                return;
            }

            foreach (var headset in headsets)
            {
                cortexLogger.LogInfo($"Headset Found: ID={headset.HeadsetID}, Status={headset.Status}");
            }

            if (headsets.Count > 0 && !_hasHeadsetConnected)
            {
                Headset _wantedHeadset = new Headset();
                foreach (var headsetItem in headsets)
                {
                    if (!String.IsNullOrEmpty(_wantedHeadsetId) && _wantedHeadsetId == headsetItem.HeadsetID)
                    {
                        _wantedHeadset = headsetItem;
                    }
                }

                if (String.IsNullOrEmpty(_wantedHeadsetId))
                {
                    // set wanted headset is first headset
                    _wantedHeadset = headsets.First<Headset>();
                    _wantedHeadsetId = _wantedHeadset.HeadsetID;
                }

                if (_wantedHeadset.Status == "discovered")
                {
                    cortexLogger.LogInfo($"Connecting to headset {_wantedHeadset.HeadsetID}...");
                    _ctxClient.ControlDevice("connect", _wantedHeadset.HeadsetID, new JObject());

                    // prepare flex mapping if the headset is EPOC Flex
                    JObject flexMappings = new JObject();
                    if (_wantedHeadset.HeadsetID.IndexOf("FLEX", StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        // For an Epoc Flex headset, we need a mapping
                        flexMappings = JObject.Parse(Config.FlexMapping);
                    }
                    _ctxClient.ControlDevice("connect", _wantedHeadset.HeadsetID, flexMappings);
                }
                else if (_wantedHeadset.Status == "connected")
                {
                    OnHeadsetConnected?.Invoke(this, _wantedHeadsetId);
                    _hasHeadsetConnected = true;
                }
            }
            else
            {
                cortexLogger.LogError(" No headset available. Please connect headset to the machine");
            }
        }

        // Create Timer for headset finding
        private void SetTimer()
        {
            // Create a timer with 5 seconds
            _aTimer = new Timer(5000);

            // Hook up the Elapsed event for the timer. 
            _aTimer.Elapsed += OnTimedEvent;
            _aTimer.AutoReset = true;
            _aTimer.Enabled = true;
        }

        private void OnTimedEvent(object sender, ElapsedEventArgs e)
        {
            if (!_hasHeadsetConnected && _isAutoConnect)
            {
                // Query headset again
                _ctxClient.QueryHeadsets("");
            }
        }
    }
}
