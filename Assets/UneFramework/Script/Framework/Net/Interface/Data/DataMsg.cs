using System;
using System.Text;
public enum DataCode
{
    Error = 0,
    Hello = 1,
    Message = 2,
    Move = 3,
    // 添加其他类型
}

public class DataMsg
{
    public DataCode Code { get; set; }
    public string Data { get; set; }

    public DataMsg(DataCode code, string data)
    {
        Code = code;
        Data = data;
    }

    // 将 DataMsg 转换为字节数组（用于发送）
    public byte[] ToBytes()
    {
        byte[] codeBytes = BitConverter.GetBytes((int)Code); // DataCode 转换为字节数组
        byte[] dataBytes = Encoding.UTF8.GetBytes(Data); // Data 转换为字节数组

        byte[] msg = new byte[codeBytes.Length + dataBytes.Length];
        Buffer.BlockCopy(codeBytes, 0, msg, 0, codeBytes.Length);
        Buffer.BlockCopy(dataBytes, 0, msg, codeBytes.Length, dataBytes.Length);

        return msg;
    }

    // 从字节数组中解析出 DataMsg
    public static DataMsg FromBytes(byte[] bytes)
    {
        int code = BitConverter.ToInt32(bytes, 0);
        string data = Encoding.UTF8.GetString(bytes, 4, bytes.Length - 4); // 跳过 4 字节的 DataCode

        return new DataMsg((DataCode)code, data);
    }
}
