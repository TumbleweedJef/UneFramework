using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;

namespace UneFramework
{
    public class UDPServer : MonoBehaviour
    {
        private const int ListenPort = 60111;  // 服务器监听的 UDP 端口
        private const int TcpListenPort = 60113;  // 服务器监听的 TCP 端口
        private UdpClient udpServer;
        private IPEndPoint udpEndPoint;
        private TcpListener tcpListener;
        private TcpClient tcpClient;

        void Start()
        {
            // 初始化 UDP 服务器
            udpServer = new UdpClient(ListenPort);
            udpEndPoint = new IPEndPoint(IPAddress.Any, ListenPort);

            // 启动异步接收 UDP 消息
            BeginReceive();

            // 初始化 TCP 服务器并开始监听
            tcpListener = new TcpListener(IPAddress.Any, TcpListenPort);
            tcpListener.Start();
            Debug.Log($"TCP 服务器正在监听端口 {TcpListenPort}");

            // 异步接受 TCP 客户端连接
            tcpListener.BeginAcceptTcpClient(TcpAcceptCallback, null);
        }

        // 开始异步接收 UDP 消息
        private void BeginReceive()
        {
            udpServer.BeginReceive(ReceiveCallback, null);
        }

        // 异步接收 UDP 消息的回调
        private void ReceiveCallback(IAsyncResult ar)
        {
            try
            {
                byte[] receivedBytes = udpServer.EndReceive(ar, ref udpEndPoint);
                string receivedMessage = Encoding.UTF8.GetString(receivedBytes);

                // 如果收到 Discovery Request 消息，回复客户端的 IP 地址
                if (receivedMessage == "Discovery Request")
                {
                    string response = udpEndPoint.Address.ToString();  // 返回服务器的 IP 地址
                    byte[] responseBytes = Encoding.UTF8.GetBytes(response);

                    // 服务器向客户端的 60112 端口发送数据
                    IPEndPoint clientEndPoint = new IPEndPoint(IPAddress.Parse("客户端的IP地址"), 60112);  // 客户端的 IP 地址
                    udpServer.Send(responseBytes, responseBytes.Length, clientEndPoint);
                    Debug.Log($"服务器回复客户端的 IP 地址: {response}");
                }

                // 继续监听下一个 UDP 消息
                BeginReceive();
            }
            catch (Exception ex)
            {
                Debug.LogError($"UDP 接收错误: {ex.Message}");
            }
        }

        // 异步接受 TCP 客户端连接的回调
        private void TcpAcceptCallback(IAsyncResult ar)
        {
            try
            {
                tcpClient = tcpListener.EndAcceptTcpClient(ar);
                Debug.Log("TCP 客户端已连接");

                // 继续监听其他 TCP 客户端
                tcpListener.BeginAcceptTcpClient(TcpAcceptCallback, null);

                // 启动 TCP 数据处理
                ProcessTcpData();
            }
            catch (Exception ex)
            {
                Debug.LogError($"TCP 连接错误: {ex.Message}");
            }
        }

        // 处理 TCP 客户端发送的数据
        private void ProcessTcpData()
        {
            if (tcpClient != null && tcpClient.Connected)
            {
                NetworkStream stream = tcpClient.GetStream();
                byte[] buffer = new byte[1024];

                // 异步读取客户端数据
                stream.BeginRead(buffer, 0, buffer.Length, TcpReadCallback, buffer);
            }
        }

        // 异步读取 TCP 数据的回调
        private void TcpReadCallback(IAsyncResult ar)
        {
            try
            {
                byte[] buffer = (byte[])ar.AsyncState;
                NetworkStream stream = tcpClient.GetStream();
                int bytesRead = stream.EndRead(ar);

                if (bytesRead > 0)
                {
                    string receivedMessage = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    Debug.Log($"接收到 TCP 消息: {receivedMessage}");

                    // 这里可以根据收到的消息进行相应处理
                }

                // 继续读取数据
                ProcessTcpData();
            }
            catch (Exception ex)
            {
                Debug.LogError($"TCP 数据读取错误: {ex.Message}");
            }
        }

        void OnApplicationQuit()
        {
            // 关闭 UDP 服务器
            udpServer?.Close();
            Debug.Log("UDP 服务器已关闭");

            // 关闭 TCP 服务器
            tcpListener?.Stop();
            tcpClient?.Close();
            Debug.Log("TCP 服务器已关闭");
        }
    }
}