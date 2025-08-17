using System.Diagnostics;
using System.Numerics;
using System.Runtime.Serialization;

namespace Shared.Domain.Models.Legacy;

//https://referencesource.microsoft.com/#mscorlib/system/guid.cs
[DebuggerDisplay("{ToString()}")]
[Serializable]
public struct Uuid : IComparer<Uuid>, IEquatable<Uuid>, ISerializable
{
    public const int ByteArrayLength = 16;
    public const int UuidLength = 22;

    private readonly byte _a;
    private readonly byte _b;
    private readonly byte _c;
    private readonly byte _d;
    private readonly byte _e;
    private readonly byte _f;
    private readonly byte _g;
    private readonly byte _h;
    private readonly byte _i;
    private readonly byte _j;
    private readonly byte _k;
    private readonly byte _l;
    private readonly byte _m;
    private readonly byte _n;
    private readonly byte _o;
    private readonly byte _p;

    public Uuid(string value)
    {
        if (string.IsNullOrEmpty(value)) throw new ArgumentNullException(nameof(value));
        if (value.Length != UuidLength) throw new ArgumentException($"The uuid length must be {UuidLength}", nameof(value));

        var byteArray = Convert.FromBase64String($"{value.Replace('_', '/').Replace('-', '+')}==");
        _a = byteArray[0];
        _b = byteArray[1];
        _c = byteArray[2];
        _d = byteArray[3];
        _e = byteArray[4];
        _f = byteArray[5];
        _g = byteArray[6];
        _h = byteArray[7];
        _i = byteArray[8];
        _j = byteArray[9];
        _k = byteArray[10];
        _l = byteArray[11];
        _m = byteArray[12];
        _n = byteArray[13];
        _o = byteArray[14];
        _p = byteArray[15];
    }

    public Uuid(Guid value)
    {
        var byteArray = value.ToByteArray();
        _a = byteArray[0];
        _b = byteArray[1];
        _c = byteArray[2];
        _d = byteArray[3];
        _e = byteArray[4];
        _f = byteArray[5];
        _g = byteArray[6];
        _h = byteArray[7];
        _i = byteArray[8];
        _j = byteArray[9];
        _k = byteArray[10];
        _l = byteArray[11];
        _m = byteArray[12];
        _n = byteArray[13];
        _o = byteArray[14];
        _p = byteArray[15];
    }

    public Uuid(byte[] value)
    {
        if (value == null) throw new ArgumentNullException(nameof(value));
        if (value.Length != ByteArrayLength) throw new ArgumentException($"The byte array size must be {ByteArrayLength}", nameof(value));

        _a = value[0];
        _b = value[1];
        _c = value[2];
        _d = value[3];
        _e = value[4];
        _f = value[5];
        _g = value[6];
        _h = value[7];
        _i = value[8];
        _j = value[9];
        _k = value[10];
        _l = value[11];
        _m = value[12];
        _n = value[13];
        _o = value[14];
        _p = value[15];
    }

    public Uuid(int value)
    {
        var bytes = BitConverter.GetBytes(value);
        var byteArray = Combine(bytes, new byte[12]);
        _a = byteArray[0];
        _b = byteArray[1];
        _c = byteArray[2];
        _d = byteArray[3];
        _e = byteArray[4];
        _f = byteArray[5];
        _g = byteArray[6];
        _h = byteArray[7];
        _i = byteArray[8];
        _j = byteArray[9];
        _k = byteArray[10];
        _l = byteArray[11];
        _m = byteArray[12];
        _n = byteArray[13];
        _o = byteArray[14];
        _p = byteArray[15];
    }

    public Uuid(long value)
    {
        var bytes = BitConverter.GetBytes(value);
        var byteArray = Combine(bytes, new byte[8]);
        _a = byteArray[0];
        _b = byteArray[1];
        _c = byteArray[2];
        _d = byteArray[3];
        _e = byteArray[4];
        _f = byteArray[5];
        _g = byteArray[6];
        _h = byteArray[7];
        _i = byteArray[8];
        _j = byteArray[9];
        _k = byteArray[10];
        _l = byteArray[11];
        _m = byteArray[12];
        _n = byteArray[13];
        _o = byteArray[14];
        _p = byteArray[15];
    }

    public static Uuid NewUuid()
    {
        return new Uuid(Guid.NewGuid());
    }

    private static byte[] Combine(byte[] first, byte[] second)
    {
        var result = new byte[first.Length + second.Length];
        Buffer.BlockCopy(first, 0, result, 0, first.Length);
        Buffer.BlockCopy(second, 0, result, first.Length, second.Length);
        return result;
    }

    public Guid ToGuid()
    {
        return new Guid(ToByteArray());
    }

    public Guid? ToNullable()
    {
        return ToGuid();
    }

    public byte[] ToByteArray()
    {
        byte[] byteArray = { _a, _b, _c, _d, _e, _f, _g, _h, _i, _j, _k, _l, _m, _n, _o, _p };
        return byteArray;
    }

    public static Uuid Parse(string value)
    {
        return new Uuid(value);
    }

    public static bool TryParse(string value, out Uuid uuid)
    {
        uuid = default;
        if (string.IsNullOrEmpty(value)) return false;

        try
        {
            uuid = new Uuid(value);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static Uuid Parse(Guid value)
    {
        return new Uuid(value);
    }

    public static bool TryParse(Guid value, out Uuid uuid)
    {
        uuid = default;

        try
        {
            uuid = new Uuid(value);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static Uuid Parse(byte[] value)
    {
        return new Uuid(value);
    }

    public static bool TryParse(byte[] value, out Uuid uuid)
    {
        try
        {
            uuid = new Uuid(value);
            return true;
        }
        catch
        {
            uuid = default;
            return false;
        }
    }

    public static implicit operator string(Uuid uuid)
    {
        return uuid.ToString();
    }

    public static implicit operator Guid(Uuid uuid)
    {
        return uuid.ToGuid();
    }

    public static implicit operator Guid?(Uuid uuid)
    {
        return uuid.ToNullable();
    }

    public static implicit operator byte[](Uuid uuid)
    {
        return uuid.ToByteArray();
    }

    public override bool Equals(object obj)
    {
        if (obj == null || !(obj is Uuid)) return false;

        var uniqueId = (Uuid)obj;

        return Equals(uniqueId);
    }

    public static bool operator ==(Uuid left, Uuid right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Uuid left, Uuid right)
    {
        return !(left == right);
    }

    public bool Equals(Uuid other)
    {
        if (other._a != _a) return false;
        if (other._b != _b) return false;
        if (other._c != _c) return false;
        if (other._d != _d) return false;
        if (other._e != _e) return false;
        if (other._f != _f) return false;
        if (other._g != _g) return false;
        if (other._h != _h) return false;
        if (other._i != _i) return false;
        if (other._j != _j) return false;
        if (other._k != _k) return false;
        if (other._l != _l) return false;
        if (other._m != _m) return false;
        if (other._n != _n) return false;
        if (other._o != _o) return false;
        if (other._p != _p) return false;

        return true;
    }

    public int Compare(Uuid x, Uuid y)
    {
        if (x._a > y._a) return 1;
        if (x._a < y._a) return -1;

        if (x._b > y._b) return 1;
        if (x._b < y._b) return -1;

        if (x._c > y._c) return 1;
        if (x._c < y._c) return -1;

        if (x._d > y._d) return 1;
        if (x._d < y._d) return -1;

        if (x._e < y._e) return 1;
        if (x._e > y._e) return -1;

        if (x._f < y._f) return 1;
        if (x._f > y._f) return -1;

        if (x._g < y._g) return 1;
        if (x._g > y._g) return -1;

        if (x._h < y._h) return 1;
        if (x._h > y._h) return -1;

        if (x._h < y._h) return 1;
        if (x._h > y._h) return -1;

        if (x._h < y._h) return 1;
        if (x._h > y._h) return -1;

        if (x._h < y._h) return 1;
        if (x._h > y._h) return -1;

        if (x._h < y._h) return 1;
        if (x._h > y._h) return -1;

        if (x._h < y._h) return 1;
        if (x._h > y._h) return -1;

        if (x._h < y._h) return 1;
        if (x._h > y._h) return -1;

        if (x._h < y._h) return 1;
        if (x._h > y._h) return -1;

        if (x._h < y._h) return 1;
        if (x._h > y._h) return -1;

        return 0;
    }

    //[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
    void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
    {
        //info?.AddValue(nameof(_a), _a);
        //info?.AddValue(nameof(_b), _b);
        //info?.AddValue(nameof(_c), _c);
        //info?.AddValue(nameof(_d), _d);
        //info?.AddValue(nameof(_e), _e);
        //info?.AddValue(nameof(_f), _f);
        //info?.AddValue(nameof(_g), _g);
        //info?.AddValue(nameof(_h), _h);
        //info?.AddValue(nameof(_i), _i);
        //info?.AddValue(nameof(_j), _j);
        //info?.AddValue(nameof(_k), _k);
        //info?.AddValue(nameof(_l), _l);
        //info?.AddValue(nameof(_m), _m);
        //info?.AddValue(nameof(_n), _n);
        //info?.AddValue(nameof(_o), _o);
        //info?.AddValue(nameof(_p), _p);
        info?.AddValue(nameof(Uuid), ToString());
    }

    private Uuid(SerializationInfo info, StreamingContext streamingContext) : this((string)info.GetValue(nameof(Uuid), typeof(string)))
    {
        //_a = (byte)info.GetValue(nameof(_a), typeof(byte));
        //_b = (byte)info.GetValue(nameof(_b), typeof(byte));
        //_c = (byte)info.GetValue(nameof(_c), typeof(byte));
        //_d = (byte)info.GetValue(nameof(_d), typeof(byte));
        //_e = (byte)info.GetValue(nameof(_e), typeof(byte));
        //_f = (byte)info.GetValue(nameof(_f), typeof(byte));
        //_g = (byte)info.GetValue(nameof(_g), typeof(byte));
        //_h = (byte)info.GetValue(nameof(_h), typeof(byte));
        //_i = (byte)info.GetValue(nameof(_i), typeof(byte));
        //_j = (byte)info.GetValue(nameof(_j), typeof(byte));
        //_k = (byte)info.GetValue(nameof(_k), typeof(byte));
        //_l = (byte)info.GetValue(nameof(_l), typeof(byte));
        //_m = (byte)info.GetValue(nameof(_m), typeof(byte));
        //_n = (byte)info.GetValue(nameof(_n), typeof(byte));
        //_o = (byte)info.GetValue(nameof(_o), typeof(byte));
        //_p = (byte)info.GetValue(nameof(_p), typeof(byte));
    }

    public override int GetHashCode()
    {
        return new BigInteger(ToByteArray()).GetHashCode();
    }

    public override string ToString()
    {
        return Convert.ToBase64String(ToByteArray()).Substring(0, UuidLength).Replace('/', '_').Replace('+', '-');
    }
}