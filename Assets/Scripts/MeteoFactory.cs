using UnityEngine;

public class MeteoFactory : MonoBehaviour
{
    public PlayerMovement playerMovement;
    public TimerManager timerManager;
    public UpgradeManager upgradeManager;
    public int sizeMap;
    
    public float minSafeDistance;

    public Transform specialParent;

    public SfxManager sfxManager;



    public void KillMeteo(){
        foreach (Transform child in transform){
            if (child.GetComponent<WindManager>() || child.CompareTag("WALL")) child.GetComponent<Animator>().Play("end");
            else if (child.GetComponent<TornadoManager>() || child.GetComponent<Thunderbolt>()) child.GetComponent<Animator>().Play("delete");

            foreach (Collider2D col in child.GetComponents<Collider2D>()){
                if (col.isTrigger) Destroy(col);
            }
        }

        Invoke("KillObjects", 0.5f);
    }

    void KillObjects(){
        foreach (Transform child in transform){
            Destroy(child.gameObject);
        }
    }

    public void KillSpecials(){
        foreach (Transform child in specialParent){
            Destroy(child.gameObject);
        }
    }


    public void SummonMeteo(){
        SummonTornado();
        SummonCloud();
        SummonWinds();
        SummonWalls();
    }



    //TORNADO
    public GameObject tornadoPrefab;
    public UpgradeData tornado_amount;
    public UpgradeData tornado_faster;
    public UpgradeData tornado_strength;
    public UpgradeData tornado_range;
    public UpgradeData tornado_unpredictable;
    float randomDelayAttack;
    void SummonTornado(){
        int amount = upgradeManager.GetUpgradeLevel(tornado_amount);

        randomDelayAttack = -1;
        if (upgradeManager.GetUpgradeLevel(tornado_unpredictable) == 1){
            randomDelayAttack = Random.Range(1f, timerManager.GetTimeMax() - 0.5f);
            Invoke("FocusSound", randomDelayAttack - 0.1f);
        }

        for (int i = 0; i < amount; i++){
            GameObject obj = Instantiate(tornadoPrefab);
            obj.transform.position = GetRandomSideSafePosition();
            obj.transform.parent = transform;

            if (upgradeManager.GetUpgradeLevel(tornado_faster) == 1){
                obj.GetComponent<TornadoManager>().speed = tornado_faster.value;
            }
            if (upgradeManager.GetUpgradeLevel(tornado_strength) == 1){
                obj.GetComponent<TornadoManager>().strenght = tornado_strength.value;
            }
            if (upgradeManager.GetUpgradeLevel(tornado_range) == 1){
                obj.GetComponent<TornadoManager>().range = tornado_range.value;
            }
            if (upgradeManager.GetUpgradeLevel(tornado_unpredictable) == 1){
                obj.GetComponent<TornadoManager>().SetUnpredictableDelay(randomDelayAttack);
            }
        }
    }
    void FocusSound(){
        sfxManager.ApplySFX("focus");
    }

    //CLOUDS
    public GameObject cloudPrefab;
    public UpgradeData cloud_create;
    public UpgradeData cloud_faster;
    public UpgradeData cloud_more;
    public UpgradeData cloud_stop;
    public GameObject thunderboltPrefab;
    public UpgradeData thunderbolt_amount;
    void SummonCloud(){
        int amount = upgradeManager.GetUpgradeLevel(thunderbolt_amount);
        for (int i = 0; i < amount; i++){
            float delay = Random.Range(0f, timerManager.GetTimeMax() - 2f);
            Invoke("SummonThunderbolt", delay);
        }

        if (upgradeManager.GetUpgradeLevel(cloud_create) == 0) return;

        GameObject obj = Instantiate(cloudPrefab);
        obj.transform.position = GetRandomSideSafePosition();
        obj.transform.parent = transform;

        if (upgradeManager.GetUpgradeLevel(cloud_faster) == 1){
            obj.GetComponent<Thunderbolt>().speed = cloud_faster.value;
        }
        if (upgradeManager.GetUpgradeLevel(cloud_more) == 1){
            obj.GetComponent<Thunderbolt>().minDelay -= cloud_more.value;
            obj.GetComponent<Thunderbolt>().maxDelay -= cloud_more.value;
        }
        if (upgradeManager.GetUpgradeLevel(cloud_stop) == 1){
            obj.GetComponent<Thunderbolt>().stopWhileAttacking = false;
        }
    }
    void ThunderboltSound(){
        sfxManager.ApplySFX("thunderbolt");
    }
    void SummonThunderbolt(){
        sfxManager.ApplySFX("spawn");

        float delay = thunderboltPrefab.GetComponent<Thunderbolt>().minDelay - 0.5f;
        if (upgradeManager.GetUpgradeLevel(cloud_more) == 1){
            delay -= cloud_more.value;
        }
        Invoke("ThunderboltSound", delay);

        Vector3 pos = GetRandomPosition();
        int x = (int)pos.x;
        for (int i = -sizeMap; i <= sizeMap; i++){
            GameObject tmp = Instantiate(thunderboltPrefab);
            tmp.transform.position = new Vector3(x, i);
            tmp.transform.parent = transform;
        }

        pos = GetRandomPosition();
        int y = (int)pos.y;
        for (int j = -sizeMap; j <= sizeMap; j++){
            GameObject tmp = Instantiate(thunderboltPrefab);
            tmp.transform.position = new Vector3(j, y);
            tmp.transform.parent = transform;
        }
    }

    //FOG
    public GameObject fogPrefab;
    public void AddFog(){
        sfxManager.ApplySFX("spawn");

        GameObject obj = Instantiate(fogPrefab);
        obj.transform.position = Vector3.zero;
        obj.transform.parent = specialParent;
    }

    //RAIN
    public GameObject rainPrefab;
    public void AddRain(){
        sfxManager.ApplySFX("spawn");

        GameObject obj = Instantiate(rainPrefab);
        obj.transform.position = Vector3.zero;
        obj.transform.parent = specialParent;
    }

    //WIND
    public GameObject windPrefab;
    public UpgradeData wind_create;
    public UpgradeData wind_strength;
    public UpgradeData wind_range;
    public UpgradeData wind_duration;
    void SummonWinds(){
        int amount = upgradeManager.GetUpgradeLevel(wind_create);
        for (int i = 0; i < amount; i++){
            Invoke("SummonWind", Random.Range(0f, timerManager.GetTimeMax() - 3f));
        }
    }
    void SummonWind(){
        sfxManager.ApplySFX("spawn");

        GameObject obj = Instantiate(windPrefab);
        obj.transform.position = GetRandomWallPosition();
        obj.transform.parent = transform;

        if (upgradeManager.GetUpgradeLevel(wind_strength) == 1){
            obj.GetComponent<WindManager>().strength = wind_strength.value;
        }
        if (upgradeManager.GetUpgradeLevel(wind_range) == 1){
            obj.GetComponent<WindManager>().range = wind_range.value;
        }
        if (upgradeManager.GetUpgradeLevel(wind_duration) == 1){
            obj.GetComponent<WindManager>().duration = wind_duration.value;
        }
    }

    //WALLS
    public GameObject wallPrefab_small;
    public GameObject wallPrefab_big;
    public UpgradeData wall_create;
    public UpgradeData wall_big;
    void SummonWalls(){
        int amount = upgradeManager.GetUpgradeLevel(wall_create);
        amount *= (int) wall_create.value;
        for (int i = 0; i < amount; i++){
            Invoke("SummonWall", Random.Range(0f, timerManager.GetTimeMax()));
        }
    }
    void SummonWall(){
        sfxManager.ApplySFX("spawn");

        GameObject obj = null;
        if (upgradeManager.GetUpgradeLevel(wall_big) == 0) obj = Instantiate(wallPrefab_small);
        else obj = Instantiate(wallPrefab_big);
        obj.transform.position = GetRandomPosition();
        obj.transform.parent = transform;
    }



    Vector3 GetRandomWallPosition(){
        float x = Random.Range(-sizeMap-3, sizeMap+3);
        float y = sizeMap+3;
        if (Random.Range(0, 2) == 0) y = -sizeMap-3;

        if (Random.Range(0, 2) == 0) return new Vector3(x, y);
        return new Vector3(y, x);
    }
    Vector3 GetRandomSideSafePosition(){
        Vector3 pos = GetRandomSidePosition();
        if (Vector3.Distance(pos, playerMovement.transform.position) <= minSafeDistance) return GetRandomSideSafePosition();
        return pos;
    }
    Vector3 GetRandomSidePosition(){
        float x = Random.Range(-sizeMap, sizeMap);
        float y = sizeMap;
        if (Random.Range(0, 2) == 0) y = -sizeMap;

        if (Random.Range(0, 2) == 0) return new Vector3(x, y);
        return new Vector3(y, x);
    }
    Vector3 GetRandomPosition(){
        float x = Random.Range(-sizeMap, sizeMap);
        float y = Random.Range(-sizeMap, sizeMap);
        return new Vector3(y, x);
    }
}
