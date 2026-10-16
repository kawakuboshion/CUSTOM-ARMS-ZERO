using System;
using UnityEngine;


namespace Effect
{
    public interface IVfxParameter { }

    [Serializable] public class VfxParameter<T> : IVfxParameter 
    { 
        public string parameterName; 
        public float value; 
    }
}
