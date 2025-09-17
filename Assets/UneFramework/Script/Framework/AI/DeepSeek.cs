using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Collections;
using UneFramework;

public class DeepSeekRespEvent : GameEvent
{
    public string data;
}

public class DeepSeek : Singleton<DeepSeek>
{
    [Header("API 配置")]
    [SerializeField] private string apiKey = "your-api-DisplayName"; // 需替换为实际API密钥
    [SerializeField] private string apiEndpoint = "https://api.deepseek.com/v1/chat/completions";
    [SerializeField] private string modelVersion = "deepseek-chat"; // 可选模型：deepseek-r1/deepseek-v3

    [Header("对话参数")]
    [Range(0, 2)] public float temperature = 0.7f;
    [Range(1, 4000)] public int maxTokens = 500;

    [Header("角色设定")]
    [TextArea(3, 10)]
    public string systemPrompt = "你是虚拟助手Unity-Chan，擅长用活泼的语气回答Unity技术问题";

    private bool mIsWating;
    private List<Message> conversationHistory = new List<Message>();

    void Start()
    {
        InitializeConversation();
    }

    private void InitializeConversation()
    {
        conversationHistory.Add(new Message
        {
            role = "system",
            content = systemPrompt
        });
    }

    public static void DS_SendChat(string str)
    {
        DeepSeek.Instance.SendChat(str);
    }

    public void SendChat(string str)
    {
        if (mIsWating)
        {
            return;
        }

        mIsWating = true;
        StartCoroutine(SendChatRequest(str));
    }


    IEnumerator SendChatRequest(string str)
    {
        string userMessage = str;
        if (string.IsNullOrEmpty(userMessage))
        {
            Debug.LogWarning("输入内容为空");
            mIsWating = false;
            yield break;
        }

        // 添加用户消息到历史记录
        conversationHistory.Add(new Message
        {
            role = "user",
            content = userMessage
        });

        // 构建请求体
        var requestBody = new
        {
            model = modelVersion,
            messages = conversationHistory,
            temperature = temperature,
            max_tokens = maxTokens,
            stream = false
        };

        string jsonBody = JsonConvert.SerializeObject(requestBody);
        Debug.Log($"[Debug] 请求体内容:\n{jsonBody}"); // 调试标记2

        byte[] postData = System.Text.Encoding.UTF8.GetBytes(jsonBody);

        using (UnityWebRequest request = new UnityWebRequest(apiEndpoint, "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(postData);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", $"Bearer {apiKey}");
            request.SetRequestHeader("Accept", "application/json");

            yield return request.SendWebRequest();


            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"失败: {request.error}");
                mIsWating = false;
            }

            try
            {
                var response = JsonConvert.DeserializeObject<DeepSeekResponse>(request.downloadHandler.text);
                if (response.choices.Length > 0)
                {
                    string aiResponse = response.choices[0].message.content;
                    conversationHistory.Add(new Message
                    {
                        role = "assistant",
                        content = aiResponse
                    });
                    EventMgr.Instance.Broadcast(new DeepSeekRespEvent { data = aiResponse });
                    mIsWating = false;
                }
                else
                {
                    Debug.LogWarning("响应中无有效choices数据");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"反序列化失败: {e.Message}");
                mIsWating = false;
            }
        }
    }


    [System.Serializable]
    class Message
    {
        public string role;
        public string content;
    }

    [System.Serializable]
    class DeepSeekResponse
    {
        public string id;
        public string objectName;
        public long created;
        public Choice[] choices;
        public Usage usage;
    }

    [System.Serializable]
    class Choice
    {
        public int index;
        public Message message;
        public string finish_reason;
    }

    [System.Serializable]
    class Usage
    {
        public int prompt_tokens;
        public int completion_tokens;
        public int total_tokens;
    }
}