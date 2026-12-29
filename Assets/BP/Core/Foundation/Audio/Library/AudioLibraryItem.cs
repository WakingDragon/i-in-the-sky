using UnityEngine;


namespace BP.Core.Foundation.Audio
{
    //DONT NEED THIS
    [System.Serializable]
    public abstract class AudioLibraryItem 
    {
        

        [field: SerializeField]
        [field:Range(0,256)]
        public int Priority { get; private set; } = 128;
    }
}
