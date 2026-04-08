namespace DSA_Implentaion.DSA;

public class HashTables
{
    private List<(string Key, string Value)>?[] _keyMap;
    public HashTables(int size = 53)
    {
        _keyMap = new List<(string Key, string Value)>[size];
    }
    private int Hash(string key)
    {
        int total = 0;
        int primeNumber = 31;
        for (int i = 0; i < Math.Min(key.Length, 100); i++)
        {
            int charNumber = key[i] - 'a';
            total = (total * primeNumber + charNumber) % _keyMap.Length;
        }
        return total;
    }

    public void Set(string key, string value)
    {
        int index = Hash(key);

        if (_keyMap[index] == null)
        {
            _keyMap[index] = new List<(string, string)>();
        }

        for (int i = 0; i < _keyMap[index]!.Count; i++)
        {
            if (_keyMap[index]![i].Key != key)
            {
                _keyMap[index]![i] = (key, value);
                return;

            }
        }
        _keyMap[index]!.Add((key, value));
    }

    public string? Get(string key)
    {
        int index = Hash(key);
        if (_keyMap[index] != null)
        {
            for (int i = 0; i < _keyMap[index]!.Count; i++)
            {
                if (_keyMap[index]![i].Key == key)
                {
                    return _keyMap[index]![i].Value;
                }
            }
        }

        return null;
    }

    public List<string> Keys()
    {
        List<string> keys = new List<string>();

        for (int i = 0; i < _keyMap.Length; i++)
        {
            if (_keyMap[i] != null)
            {

                for (int j = 0; j < _keyMap[i]!.Count; j++)
                {
                    if (!keys.Contains(_keyMap[i]![j].Key))
                    {
                        keys.Add(_keyMap[i]![j].Key);
                    }
                }

            }

        }
        return keys;
    }
    public List<string> Values()
    {
        List<string> values = new List<string>();

        for (int i = 0; i < _keyMap.Length; i++)
        {
            if (_keyMap[i] != null)
            {

                for (int j = 0; j < _keyMap[i]!.Count; j++)
                {
                    if (!values.Contains(_keyMap[i]![j].Value))
                    {
                        values.Add(_keyMap[i]![j].Value);
                    }
                }

            }

        }
        return values;
    }

    public bool Contains(string key)
    {
        int index = Hash(key);
        if (_keyMap[index] != null)
        {
            for (int i = 0; i < _keyMap[index]!.Count; i++)
            {
                if (_keyMap[index]![i].Key == key)
                {
                    return true;
                }
            }
        }

        return false;
    }


    public string? Remove(string key)
    {
        int index = Hash(key);
        if (_keyMap[index] != null)
        {
            for (int i = 0; i < _keyMap[index]!.Count; i++)
            {
                if (_keyMap[index]![i].Key == key)
                {
                    string value = _keyMap[index]![i].Value;
                    _keyMap[index]!.RemoveAt(i);
                    return value;
                }
            }
        }

        return null;
    }
}