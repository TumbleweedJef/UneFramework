using System;
using System.Net;
using System.Net.Sockets;
using UnityEngine;
using UnityEngine.UI;
namespace UneFramework
{
    public class TCPClientSocket : MonoBehaviour, ITCPClientSocket
    {
        private const int Port = 60113; // 服务器端口
        private Socket clientSocket;
        private const int ReconnectDelay = 5; // 重新连接的时间间隔（秒）

        public Button connectButton; // 连接按钮
        public Text serverCallbackText; // 显示服务器IP的文本
        public InputField inputField;

        private string linkText;
        private bool isConnected = false; // 用于标识当前是否已连接
        private bool isReconnecting = false; // 用于标识当前是否正在尝试重连

        void Start()
        {
            clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            connectButton.onClick.AddListener(() =>
            {
                if (inputField.text != string.Empty && !isConnected)
                {
                    clientSocket.BeginConnect(new IPEndPoint(IPAddress.Parse(inputField.text), Port),
                        new AsyncCallback(ConnectCallback), null);
                }
                else if (isConnected)
                {
                    Debug.LogWarning("已经连接到服务器，无需重复连接");
                }
                else
                {
                    Debug.LogError("IP地址不能为空");
                }
            });
        }

        private void Update()
        {
            serverCallbackText.text = linkText;
        }

        private void ConnectCallback(IAsyncResult ar)
        {
            try
            {
                clientSocket.EndConnect(ar);
                isConnected = true;
                isReconnecting = false;
                Debug.Log("已连接到服务器");

                linkText = "连接成功";
                // 发送数据
                DataMsg msg = new DataMsg(DataCode.Hello, "Hello, Server!");
                SendData(msg);

                // 启动接收数据
                ReceiveData();
            }
            catch (Exception ex)
            {
                isConnected = false;
                isReconnecting = false;
                Debug.LogError($"连接服务器时出错: {ex.Message}");
                linkText = "连接失败，请稍后重试";
            }
        }

        private void SendData(DataMsg msg)
        {
            try
            {
                if (!isConnected)
                    throw new InvalidOperationException("当前未连接到服务器");

                byte[] messageBytes = msg.ToBytes(); // 使用 DataMsg 转换为字节数组
                clientSocket.Send(messageBytes);
                Debug.Log($"发送消息: {msg.Data}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"发送数据时出错: {ex.Message}");
                // 发送数据失败时，关闭连接并更新状态
                CloseConnection();
                linkText = "发送数据失败，已断开连接";
            }
        }

        private void ReceiveData()
        {
            try
            {
                if (!isConnected)
                    throw new InvalidOperationException("当前未连接到服务器");

                byte[] buffer = new byte[1024];
                clientSocket.BeginReceive(buffer, 0, buffer.Length, SocketFlags.None, new AsyncCallback(ReceiveCallback),
                    buffer);
            }
            catch (Exception ex)
            {
                Debug.LogError($"接收数据时出错: {ex.Message}");
                linkText = "连接丢失，正在尝试重新连接...";
                CloseConnection();
                // 尝试重新连接
                TryReconnect();
            }
        }

        private void ReceiveCallback(IAsyncResult ar)
        {
            try
            {
                byte[] buffer = (byte[])ar.AsyncState;
                int bytesRead = clientSocket.EndReceive(ar);

                if (bytesRead > 0)
                {
                    DataMsg receivedMsg = DataMsg.FromBytes(buffer); // 从字节数组解析为 DataMsg
                    Debug.Log($"接收到服务器消息: {receivedMsg.Data}");

                    // 继续接收数据
                    ReceiveData();
                }
                else
                {
                    // 服务器关闭连接
                    Debug.LogWarning("服务器关闭了连接");
                    linkText = "服务器关闭了连接";
                    CloseConnection();
                    TryReconnect();
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"数据读取时出错: {ex.Message}");
                linkText = "连接丢失，正在尝试重新连接...";
                CloseConnection();
                TryReconnect();
            }
        }

        private void CloseConnection()
        {
            if (clientSocket.Connected)
            {
                clientSocket.Close();
                isConnected = false;
            }
        }

        private void TryReconnect()
        {
            if (isReconnecting)
                return;

            isReconnecting = true;
            Debug.Log("正在尝试重新连接...");

            Invoke(nameof(Reconnect), ReconnectDelay);
        }

        private void Reconnect()
        {
            if (inputField.text != string.Empty)
            {
                clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                clientSocket.BeginConnect(new IPEndPoint(IPAddress.Parse(inputField.text), Port),
                    new AsyncCallback(ConnectCallback), null);
            }
            else
            {
                linkText = "IP地址不能为空，无法重新连接";
                isReconnecting = false;
            }
        }

        void OnApplicationQuit()
        {
            if (clientSocket != null && clientSocket.Connected)
            {
                clientSocket.Close();
            }
            Debug.Log("TCP 客户端已关闭");
        }

        public void SendMsg(DataMsg dataMsg)
        {
            if (isConnected)
            {
                SendData(dataMsg);
            }
            else
            {
                Debug.LogWarning("当前未连接到服务器，无法发送消息");
            }
        }
    }

}