using FishNet;
using FishNet.Managing;
using UnityEngine;

namespace PDSWARS.Networking {

    public class JoinGame : MonoBehaviour {

        public NetworkManager NetworkManager {
            get {
                if (_networkManager == null)
                    return _networkManager = FindAnyObjectByType<NetworkManager>();
                return _networkManager;
            }
        }
        private NetworkManager _networkManager;

        public TMPro.TMP_InputField fieldServer;
        public bool autostartServerIfEditor = true;
        
        private void Start() {
            #if UNITY_EDITOR
            if (!autostartServerIfEditor)
                return;
            HostServer();
            #endif
        }

        public void Join() {
            ushort.TryParse(PlayerPrefs.GetString("ServerPort", "7770"), out var port);
            NetworkManager?.ClientManager.StartConnection(string.IsNullOrEmpty(fieldServer.text) ? PlayerPrefs.GetString("ServerAddress", "localhost") : fieldServer.text, port);
        }

        public void HostServer() {
            ushort.TryParse(PlayerPrefs.GetString("ServerPort", "7770"), out var port);
            InstanceFinder.ServerManager.StartConnection(port); 
            gameObject.SetActive(false);
        }

    }

}