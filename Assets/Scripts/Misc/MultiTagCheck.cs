using UnityEngine;

public static class MultiTagCheck 
{
    static public bool CompareTags(GameObject gameObject, string[] tags)
    {
        for (int i = 0; i<tags.Length; i++)
        {
            if (gameObject.CompareTag(tags[i]))
            {
                return true;
            }
        }
        return false;
    }
}