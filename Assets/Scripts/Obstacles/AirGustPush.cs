using System;
using UnityEngine;

public class AirGustPush : MonoBehaviour
{
    public float GustStrength;
    public PlayerData PlayerDataRef;
    [SerializeField] private GameObject[] gameObjects;
    void Start()
    {
        PlayerDataRef.inAirGust = false;
        InvokeRepeating("PhysicsUpdate",UnityEngine.Random.Range(0f,0.25f),0.02f);
    }
    void PhysicsUpdate()
    {
        foreach(var obj in gameObjects)
        {
            obj.GetComponent<ForceManager>().AddForce(0f, GustStrength * (Time.timeScale == 1 ? 1 : 0));
        }
    }
    public void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (UserInput.Instance.MovementInput.y > -0.5f && !GroundCheck.Instance._IsGrounded)
            {
                PlayerDataRef.inAirGust = true;
                AddObjectToList(other.gameObject);
            }
            else
            {
                RemoveObjectFromList(other.gameObject);
            }
        }
        if (other.gameObject.CompareTag("Enemy"))
        {
            EnemyGroundCheck enemyGroundCheck = other.gameObject.GetComponentInChildren<EnemyGroundCheck>();
            if (enemyGroundCheck != null && !enemyGroundCheck._IsGrounded)
            {
                AddObjectToList(other.gameObject);
                switch(other.gameObject.name)
                {
                    case("Slime"):
                        SlimeStateManager SlimeStateManagerRef;
                        SlimeStateManagerRef = other.gameObject.GetComponent<SlimeStateManager>();
                        SlimeStateManagerRef.floating = true;
                        SlimeStateManagerRef.floatingType = SlimeStateManager.FloatingType.AirGust;
                        return;
                }
            }
            else
            {
                RemoveObjectFromList(other.gameObject);
                switch(other.gameObject.name)
                {
                    case("Slime"):
                        SlimeStateManager SlimeStateManagerRef;
                        SlimeStateManagerRef = other.gameObject.GetComponent<SlimeStateManager>();
                        SlimeStateManagerRef.floating = false;
                        return;
                }
            }
        }
    }
    public void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            RemoveObjectFromList(other.gameObject);
        }
        if (other.gameObject.CompareTag("Enemy"))
        {
            RemoveObjectFromList(other.gameObject);
            switch(other.gameObject.name)
            {
                case("Slime"):
                    SlimeStateManager SlimeStateManagerRef;
                    SlimeStateManagerRef = other.gameObject.GetComponent<SlimeStateManager>();
                    SlimeStateManagerRef.floating = false;
                    return;
            }
        }
    }
    void AddObjectToList(GameObject other)
    {
        foreach(var obj in gameObjects)
        {
            if(obj == other)
            {
                return;
            }
        }
        Array.Resize(ref gameObjects, gameObjects.Length + 1);
        gameObjects[gameObjects.Length-1] = other;
    }
    void RemoveObjectFromList(GameObject other)
    {
        int objLoc = -1;
        for(int i = 0; i < gameObjects.Length; i++)
        {
            if(gameObjects[i] == other)
            {
                objLoc = i;
                break;
            }
        }
        if (objLoc == -1)
        {
            Debug.Log("Object \"" + other + "\" not found.");
            return;
        }
        gameObjects[objLoc] = null;
        for(int i = objLoc; i < gameObjects.Length-1; i++)
        {
            //Debug.Log("Moved object: " + gameObjects[i+1] + " @ " + (i+1) + " To: " + i + " Replacing: " + gameObjects[i]);
            gameObjects[i] = gameObjects[i+1];
            gameObjects[i+1] = null;
        }
        Array.Resize(ref gameObjects, gameObjects.Length - 1);
    }
}
