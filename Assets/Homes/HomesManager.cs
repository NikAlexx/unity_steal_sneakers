using UnityEngine;

public class HomesManager : MonoBehaviour
{
    public static HomesManager Instance;
    public HomeOne[] homes;
    public void Start()
    {
        Instance = this;
        if (SaveManager.Data != null)
        {
            if (SaveManager.Data.Homes == null)
            {
                SaveManager.Data.Homes = new HomeOne.Data[homes.Length];
                SaveManager.Data.Homes[0] = new HomeOne.Data();
                SaveManager.Data.Homes[0].unlock = true;
            }

            homes[0].Init(SaveManager.Data.Homes[0]);

            for (int i = 1; i < homes.Length; i++)
            {
                var home = homes[i];
                var homeFromData = SaveManager.Data.Homes[i];

                if(homeFromData == null)
                {
                    home.data = new HomeOne.Data();
                    homeFromData = homes[i].data;
                }
                if(homeFromData.unlock)
                {
                    home.Init(homeFromData);
                }
                else
                {
                    home.data = homeFromData;
                }
                //SaveManager.Data.Homes[i] = homes[i].data;
            }
        }
    }
}
public partial class GameData
{
    public HomeOne.Data[] Homes = null;
    public int homePrise = 100000;
}