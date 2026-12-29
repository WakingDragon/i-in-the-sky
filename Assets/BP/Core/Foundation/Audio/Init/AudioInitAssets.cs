namespace BP.Core.Foundation.Audio
{
    [System.Serializable]
    public struct AudioInitAssets
    {
        public AudioMasterSettingsAsset MasterAsset;
        public AudioLibrary Library;

        public AudioInitAssets(
            AudioMasterSettingsAsset masterAsset,
            AudioLibrary library
            )
        {
            MasterAsset = masterAsset;
            Library = library;
        }
    }
}
