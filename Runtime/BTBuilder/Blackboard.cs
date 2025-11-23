using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System;

namespace Utilities
{
    [Serializable]
    public class BlackBoardVar<V>
    {
        public string name;
        public V value;
    }
    [Serializable]
    public struct BlackBoardElements
    {
        public List<BlackBoardVar<int>> ints;
        public List<BlackBoardVar<float>> floats;
        public List<BlackBoardVar<bool>> bools;
        public List<BlackBoardVar<string>> strings;
        public List<BlackBoardVar<Vector3>> vector3s;
        public List<BlackBoardVar<Vector2>> vector2s;
        public List<BlackBoardVar<UnityEngine.Object>> components;
        public List<BlackBoardVar<UnityEvent>> events;
    }
    [Serializable]
    public class Blackboard
    {
        //private FieldInfo[] fields = typeof(BlackBoardElements).GetFields(BindingFlags.Public | BindingFlags.Instance);
        public BlackBoardElements blackboard;

        #region GetData
        public int GetInt(string _dataName){
            foreach (BlackBoardVar<int> data in blackboard.ints)
            {
                if(data.name == _dataName){
                    return data.value;
                }
            }
            return 0;
        }
        public float GetFloat(string _dataName){
            foreach (BlackBoardVar<float> data in blackboard.floats)
            {
                if(data.name == _dataName){
                    return data.value;
                }
            }
            return 0;
        }
        public bool GetBool(string _dataName){
            foreach (BlackBoardVar<bool> data in blackboard.bools)
            {
                if(data.name == _dataName){
                    return data.value;
                }
            }
            return false;
        }
        public string GetString(string _dataName){
            foreach (BlackBoardVar<string> data in blackboard.strings)
            {
                if(data.name == _dataName){
                    return data.value;
                }
            }
            return "";
        }
        public Vector3 GetVector3(string _dataName){
            foreach (BlackBoardVar<Vector3> data in blackboard.vector3s)
            {
                if(data.name == _dataName){
                    return data.value;
                }
            }
            return Vector3.zero;
        }
        public Vector2 GetVector2(string _dataName){
            foreach (BlackBoardVar<Vector2> data in blackboard.vector2s)
            {
                if(data.name == _dataName){
                    return data.value;
                }
            }
            return Vector2.zero;
        }
        public object GetObject<Object>(string _dataName){
            foreach (BlackBoardVar<UnityEngine.Object> data in blackboard.components)
            {
                if(data.name == _dataName){
                    return data.value;
                }
            }
            return default(Object);
        }
        public UnityEvent GetUnityEvent(string _dataName){
            foreach (BlackBoardVar<UnityEvent> data in blackboard.events)
            {
                if(data.name == _dataName){
                    return data.value;
                }
            }
            return null;
        }
        #endregion
        #region SetData

        public void SetInt(string _dataName, int _data){
            foreach (BlackBoardVar<int> data in blackboard.ints)
            {
                if(data.name == _dataName){
                    data.value = _data;
                    return;
                }
            }
            blackboard.ints.Add(new BlackBoardVar<int>(){name = _dataName, value = _data});
        }

        public void SetFloat(string _dataName, float _data){
            foreach (BlackBoardVar<float> data in blackboard.floats)
            {
                if(data.name == _dataName){
                    data.value = _data;
                    return;
                }
            }
            blackboard.floats.Add(new BlackBoardVar<float>(){name = _dataName, value = _data});
        }

        public void SetBool(string _dataName, bool _data){
            foreach (BlackBoardVar<bool> data in blackboard.bools)
            {
                if(data.name == _dataName){
                    data.value = _data;
                    return;
                }
            }
            blackboard.bools.Add(new BlackBoardVar<bool>(){name = _dataName, value = _data});
        }

        public void SetString(string _dataName, string _data){
            foreach (BlackBoardVar<string> data in blackboard.strings)
            {
                if(data.name == _dataName){
                    data.value = _data;
                    return;
                }
            }
            blackboard.strings.Add(new BlackBoardVar<string>(){name = _dataName, value = _data});
        }

        public void SetVector3(string _dataName, Vector3 _data){
            foreach (BlackBoardVar<Vector3> data in blackboard.vector3s)
            {
                if(data.name == _dataName){
                    data.value = _data;
                    return;
                }
            }
            blackboard.vector3s.Add(new BlackBoardVar<Vector3>(){name = _dataName, value = _data});
        }

        public void SetVector2(string _dataName, Vector2 _data){
            foreach (BlackBoardVar<Vector2> data in blackboard.vector2s)
            {
                if(data.name == _dataName){
                    data.value = _data;
                    return;
                }
            }
            blackboard.vector2s.Add(new BlackBoardVar<Vector2>(){name = _dataName, value = _data});
        }

        public void SetObject(string _dataName, UnityEngine.Object _data){
            foreach(BlackBoardVar<UnityEngine.Object> data in blackboard.components)
            {
                if(data.name == _dataName){
                    data.value = _data;
                    return;
                } 
            }
            blackboard.components.Add(new BlackBoardVar<UnityEngine.Object>(){name = _dataName, value = _data});
        }

        public void SetEvent(string _dataName, UnityEvent _data)
        {
            foreach (BlackBoardVar<UnityEvent> data in blackboard.events)
            {
                if(data.name == _dataName){
                    data.value = _data;
                    return;
                }
            }
            blackboard.events.Add(new BlackBoardVar<UnityEvent>(){name = _dataName, value = _data});
        }
        /*public T GetData<T>(string name)
        {
            Type type = typeof(List<BlackBoardVar<T>>);
            foreach(FieldInfo field in fields)
            {
                string element = field.GetValue(blackboard).ToString();
                if(field.GetValue(blackboard).GetType() == type)
                {
                    foreach(T element in field.GetValue(blackboard))
                }
            }
            Debug.LogWarning("No element of type" + typeof(T) + "in blackboard");
            return default(T); 
        }*/
        #endregion
        public Dictionary<string, K> GetDict<T, K>(List<T> list) where T : BlackBoardVar<K>
        {
            Dictionary<string, K> dict = new Dictionary<string, K>();
            foreach(T item in list)
            {
                dict.Add(item.name, item.value);
            }
            return dict;
        }
    } 
}