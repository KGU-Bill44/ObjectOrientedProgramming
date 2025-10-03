using System.Xml.Serialization;
using LaboratoryWorkTwo.DrawObject;

namespace LaboratoryWorkTwo.Serialization;

public static class SerializationHelper
{
    public static void Serialize(string filePath, IEnumerable<DrawnObject> objects)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(List<DrawnObject>));
        using (StreamWriter writer = new StreamWriter(filePath))
        {
            serializer.Serialize(writer, objects.ToList());
        }
    }

    public static LinkedList<DrawnObject> Deserialize(string filePath)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(DrawnObject[]));
        DrawnObject[] objects;
        using (StreamReader writer = new StreamReader(filePath))
        {
            objects = (DrawnObject[])serializer.Deserialize(writer);
        }

        return new LinkedList<DrawnObject>(objects);
    }
}