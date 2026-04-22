using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Common.Core
{
    public class DataConversion
    {
        private static readonly List<char> hexCharList = new List<char>
        {
            '0',
            '1',
            '2',
            '3',
            '4',
            '5',
            '6',
            '7',
            '8',
            '9',
            'A',
            'B',
            'C',
            'D',
            'E',
            'F'
        };

        public static byte[] HexStringToBytes(string hex)
        {
            hex = hex.ToUpper();

            var ms = new MemoryStream();

            for (var i = 0; i < hex.Length; i++)
                if (i + 1 < hex.Length)
                    if (hexCharList.Contains(hex[i]) && hexCharList.Contains(hex[i + 1]))
                    {
                        // 这是一个合格的字节数据
                        ms.WriteByte(
                            (byte)(
                                hexCharList.IndexOf(hex[i]) * 16 + hexCharList.IndexOf(hex[i + 1])
                            )
                        );
                        i++;
                    }

            var result = ms.ToArray();
            ms.Dispose();
            return result;
        }

        /// <summary>
        ///     字节数据转化成16进制表示的字符串 ->
        ///     Byte data into a string of 16 binary representations
        /// </summary>
        /// <param name="InBytes">字节数组</param>
        /// <returns>返回的字符串</returns>
        /// <exception cref="NullReferenceException"></exception>
        /// <example>
        ///     <code lang="cs" source="HslCommunication_Net45.Test\Documentation\Samples\BasicFramework\SoftBasicExample.cs"
        ///         region="ByteToHexStringExample1" title="ByteToHexString示例" />
        /// </example>
        public static string ByteToHexString(byte[] InBytes)
        {
            return ByteToHexString(InBytes, (char)0);
        }

        /// <summary>
        ///     字节数据转化成16进制表示的字符串 ->
        ///     Byte data into a string of 16 binary representations
        /// </summary>
        /// <param name="InBytes">字节数组</param>
        /// <param name="segment">分割符</param>
        /// <returns>返回的字符串</returns>
        /// <exception cref="NullReferenceException"></exception>
        /// <example>
        ///     <code lang="cs" source="HslCommunication_Net45.Test\Documentation\Samples\BasicFramework\SoftBasicExample.cs"
        ///         region="ByteToHexStringExample2" title="ByteToHexString示例" />
        /// </example>
        public static string ByteToHexString(byte[] InBytes, char segment)
        {
            var sb = new StringBuilder();
            foreach (var InByte in InBytes)
                if (segment == 0)
                    sb.Append(string.Format("{0:X2}", InByte));
                else
                    sb.Append(string.Format("{0:X2}{1}", InByte, segment));

            if (segment != 0 && sb.Length > 1 && sb[sb.Length - 1] == segment) sb.Remove(sb.Length - 1, 1);
            return sb.ToString();
        }

       

        public static int AsciiToInt(byte ascVal)
        {
            if (ascVal >= 48 && ascVal <= 57) return ascVal - 48;
            if (ascVal >= 65 && ascVal <= 70) return ascVal - 65 + 10;
            if (ascVal >= 97 && ascVal <= 102) return ascVal - 97 + 10;
            return -1;
        }

        public static ulong ToInt(params byte[] b)
        {
            var num = 0uL;
            for (var i = 0; i < b.Length; i++) num += (uint)(b[i] << ((b.Length - i - 1) * 8));
            return num;
        }

        public static byte[] ToBin(ulong u, int length = 0)
        {
            var list = new List<byte>();
            while (u != 0)
            {
                list.Add((byte)(u & 0xFF));
                u >>= 8;
            }

            while (list.Count < length) list.Add(0);
            while (list.Count > length) list.RemoveAt(0);
            list.Reverse();
            return list.ToArray();
        }

        public static byte[] BoolArrayToByte(bool[] array)
        {
            if (array == null) return null;

            int length = array.Length % 8 == 0 ? array.Length / 8 : array.Length / 8 + 1;
            byte[] buffer = new byte[length];

            for (int i = 0; i < array.Length; i++)
            {
                int index = i / 8;
                int offect = i % 8;

                byte temp = 0;
                switch (offect)
                {
                    case 0: temp = 0x01; break;
                    case 1: temp = 0x02; break;
                    case 2: temp = 0x04; break;
                    case 3: temp = 0x08; break;
                    case 4: temp = 0x10; break;
                    case 5: temp = 0x20; break;
                    case 6: temp = 0x40; break;
                    case 7: temp = 0x80; break;
                    default: break;
                }

                if (array[i])
                    buffer[index] += temp;
            }

            return buffer;
        }

        /// <summary>
        /// 从Byte数组中提取位数组，length代表位数 ->
        /// Extracts a bit array from a byte array, length represents the number of digits
        /// </summary>
        /// <param name="InBytes">原先的字节数组</param>
        /// <param name="length">想要转换的长度，如果超出自动会缩小到数组最大长度</param>
        /// <returns>转换后的bool数组</returns>
        /// <example>
        /// <code lang="cs" source="HslCommunication_Net45.Test\Documentation\Samples\BasicFramework\SoftBasicExample.cs" region="ByteToBoolArray" title="ByteToBoolArray示例" />
        /// </example> 
        public static bool[] ByteToBoolArray(byte[] InBytes, int length)
        {
            if (InBytes == null) return null;

            if (length > InBytes.Length * 8) length = InBytes.Length * 8;
            bool[] buffer = new bool[length];

            for (int i = 0; i < length; i++)
            {
                int index = i / 8;
                int offect = i % 8;

                byte temp = 0;
                switch (offect)
                {
                    case 0: temp = 0x01; break;
                    case 1: temp = 0x02; break;
                    case 2: temp = 0x04; break;
                    case 3: temp = 0x08; break;
                    case 4: temp = 0x10; break;
                    case 5: temp = 0x20; break;
                    case 6: temp = 0x40; break;
                    case 7: temp = 0x80; break;
                    default: break;
                }

                if ((InBytes[index] & temp) == temp)
                {
                    buffer[i] = true;
                }
            }

            return buffer;
        }

        public static byte[] SpliceTwoByteArray(byte[] bytes1, byte[] bytes2)
        {
            if (bytes1 == null && bytes2 == null) return null;
            if (bytes1 == null) return bytes2;
            if (bytes2 == null) return bytes1;

            byte[] buffer = new byte[bytes1.Length + bytes2.Length];
            bytes1.CopyTo(buffer, 0);
            bytes2.CopyTo(buffer, bytes1.Length);
            return buffer;
        }

        public bool[] BytesToBool(byte[] buffer, int length)
        {
            if (length > buffer.Length * 8)
            {
                length = buffer.Length * 8;
            }

            bool[] bs = new bool[length];

            for (int i = 0; i < length; i++)
            {
                int index = i / 8;
                int offset = i % 8;

                byte temp = 0;

                switch (offset)
                {
                    case 0: temp = 0x01; break;
                    case 1: temp = 0x02; break;
                    case 2: temp = 0x03; break;
                    case 3: temp = 0x04; break;
                    case 4: temp = 0x05; break;
                    case 5: temp = 0x06; break;
                    case 6: temp = 0x07; break;
                    case 7: temp = 0x08; break;
                }

                var x = buffer[index];

                if ((x & temp) == temp)
                {
                    bs[i] = true;
                }
            }

            return bs;
        }
    }
}