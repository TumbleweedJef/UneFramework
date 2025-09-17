using System;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

namespace UneFramework
{
    public class TCPServerSocket : MonoBehaviour, ITCPServerSocket
    {
        private const int Port = 60113;  // 监听端口
        private Socket serverSocket;
        private Socket clientSocket;
        public DataMsg receivedMsg;
        void Start()
        {
            serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            serverSocket.Bind(new IPEndPoint(IPAddress.Any, Port));
            serverSocket.Listen(10);  // 最大连接数为10

            Debug.Log("TCP 服务器正在监听端口 " + Port);

            serverSocket.BeginAccept(new AsyncCallback(AcceptCallback), null);
        }

        private void AcceptCallback(IAsyncResult ar)
        {
            try
            {
                clientSocket = serverSocket.EndAccept(ar);
                Debug.Log("TCP 客户端已连接");

                serverSocket.BeginAccept(new AsyncCallback(AcceptCallback), null);
                ReceiveData();
            }
            catch (Exception ex)
            {
                Debug.LogError($"TCP 接收连接错误: {ex.Message}");
            }
        }

        private void ReceiveData()
        {
            try
            {
                byte[] buffer = new byte[1024];
                clientSocket.BeginReceive(buffer, 0, buffer.Length, SocketFlags.None, new AsyncCallback(ReceiveCallback), buffer);
            }
            catch (Exception ex)
            {
                Debug.LogError($"接收数据时出错: {ex.Message}");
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
                    receivedMsg = DataMsg.FromBytes(buffer); // 解析数据
                                                             //                Debug.Log($"接收到消息: {receivedMsg.Data}");

                    // 继续接收数据
                    ReceiveData();
                }
                else
                {
                    Debug.Log("客户端已断开连接");
                    clientSocket.Close();
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"数据读取时出错: {ex.Message}");
            }
        }

        void OnApplicationQuit()
        {
            clientSocket?.Close();
            serverSocket?.Close();
            Debug.Log("TCP 服务器已关闭");
        }

        public void SendMsg(DataMsg dataMsg)
        {
            throw new NotImplementedException();
        }
    }
}