using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
namespace UneFramework
{
    public class UDPClient : MonoBehaviour
    {
        private const int BroadcastPort = 60111;  // 广播端口为 60111
        private const int DiscoverPort = 60112;  // 客户端监听端口为 60112
        private UdpClient udpClient;
        private IPEndPoint broadcastEndPoint;
        private IPEndPoint receiveEndPoint;
        private string serverIpAddress = string.Empty;

        public Button connectButton;   // 连接按钮
        public Text serverIpText;      // 显示服务器IP的文本

        void Start()
        {
            serverIpAddress = serverIpText.text;
            // 设置广播端口
            udpClient = new UdpClient(DiscoverPort);  // 绑定客户端端口为 60112
            broadcastEndPoint = new IPEndPoint(IPAddress.Broadcast, BroadcastPort);  // 广播端口为 60111
            receiveEndPoint = new IPEndPoint(IPAddress.Any, DiscoverPort);  // 客户端监听端口为 60112

            // 设置按钮点击事件
            if (connectButton != null)
            {
                connectButton.onClick.AddListener(StartTCPConnection);  // 点击连接按钮时启动TCP连接
            }

            // 启动异步接收消息
            BeginReceive();
            // 启动一个协程定时广播UDP消息
            InvokeRepeating("SendDiscoveryRequest", 0f, 1f);  // 每1秒广播一次请求
        }

        // 广播发现服务器
        void SendDiscoveryRequest()
        {
            try
            {
                string messageToSend = "Discovery Request";
                byte[] sendBytes = Encoding.UTF8.GetBytes(messageToSend);

                udpClient.Send(sendBytes, sendBytes.Length, broadcastEndPoint);
                Debug.Log("广播消息已发送，寻找服务器...");
            }
            catch (Exception ex)
            {
                Debug.LogError($"发送广播消息时发生错误: {ex.Message}");
            }
        }

        // 开始异步接收响应
        private void BeginReceive()
        {
            udpClient.BeginReceive(ReceiveCallback, null);
        }

        // 异步接收回调
        private void ReceiveCallback(IAsyncResult ar)
        {
            try
            {
                byte[] receivedBytes = udpClient.EndReceive(ar, ref receiveEndPoint);
                string receivedMessage = Encoding.UTF8.GetString(receivedBytes);

                // 如果收到服务器IP地址，显示在UI上
                if (!string.IsNullOrEmpty(receivedMessage))
                {
                    serverIpAddress = receivedMessage;
                    serverIpText.text = "服务器IP: " + serverIpAddress;
                    Debug.Log($"接收到服务器IP地址: {serverIpAddress}");
                }

                // 继续监听下一个消息
                BeginReceive();
            }
            catch (Exception ex)
            {
                Debug.LogError($"接收响应时发生错误: {ex.Message}");
            }
        }

        // 进行TCP连接
        void StartTCPConnection()
        {
            if (string.IsNullOrEmpty(serverIpAddress))
            {
                Debug.LogError("未找到服务器IP地址");
                return;
            }

            try
            {
                // TCP连接
                TcpClient tcpClient = new TcpClient(serverIpAddress, 60113);  // 假设服务器的TCP端口是60112
                NetworkStream stream = tcpClient.GetStream();

                // 发送数据
                string messageToSend = "Hello from Unity TCP client!";
                byte[] sendBytes = Encoding.UTF8.GetBytes(messageToSend);
                stream.Write(sendBytes, 0, sendBytes.Length);
                Debug.Log($"向 {serverIpAddress} 发送了TCP消息: {messageToSend}");

                // 接收响应
                byte[] buffer = new byte[1024];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                string receivedMessage = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                Debug.Log($"接收到来自服务器的响应: {receivedMessage}");

                stream.Close();
                tcpClient.Close();
            }
            catch (Exception ex)
            {
                Debug.LogError($"TCP连接失败: {ex.Message}");
            }
        }

        void Update()
        {
            // 接收UDP响应（异步回调会处理）
        }

        void OnApplicationQuit()
        {
            udpClient?.Close();
            Debug.Log("UDP客户端已关闭");
        }
    }
}