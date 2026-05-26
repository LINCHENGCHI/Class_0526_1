using System;

public interface IName
{
    public string GetName() => ""; 
}

public interface IData : IName
{
    public string GetData() => "";
}

public interface IGroup : IName
{
    public string GetGroup() => "";
}

public class Person : IData, IGroup
{
    public string GetName()
    {
        return "Name";
    }

    public string GetData()
    {
        return "Data";
    }

    // 修正原本寫成 Get() 的地方，與 IGroup 一致
    public string GetGroup() 
    {
        return "Group";
    }
}
public class Student : IData
{
    public string GetData()
    {
        return "Data";
    }
}