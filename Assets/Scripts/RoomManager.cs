using System.Collections.Generic;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject currentRoom;
    public GameObject prevRoom;
    public GameObject lastprevRoom;

    public static RoomManager instance;
    private readonly List<GameObject> roomHistory = new List<GameObject>();
    [SerializeField] public List<GameObject> enemyPool = new List<GameObject>();

    public GameObject [] enemies;

    private int currentRoomIndex = -1;

    public GameObject[] prefabRooms;
    public GameObject finalRoom;
    public int numOfRoomGen;
    float xOffSet = 37.5f;

    void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        RoomGen();
    }

    void RoomGen()
    {
        for(int x = 0; x < numOfRoomGen; x++)
        {
            Instantiate(prefabRooms[Random.Range(0,prefabRooms.Length)], new Vector3( (x+1) * xOffSet, 0, 0), Quaternion.identity);
        }
        Instantiate(finalRoom, new Vector3( (numOfRoomGen+1) * xOffSet, 0, 0), Quaternion.identity);
    }

    public void EnterRoom(GameObject room)
    {
        if(room == currentRoom)
        {
            return;
        }

        GameObject previousCurrentRoom = currentRoom;
        int previousRoomIndex = currentRoomIndex;
        int roomIndex = roomHistory.IndexOf(room);

        if(roomIndex < 0)
        {
            if(currentRoomIndex >= 0 && currentRoomIndex < roomHistory.Count - 1)
            {
                roomHistory.RemoveRange(currentRoomIndex + 1, roomHistory.Count - currentRoomIndex - 1);
            }

            roomHistory.Add(room);
            roomIndex = roomHistory.Count - 1;
        }

        bool movingBackward = roomIndex < previousRoomIndex;
        currentRoomIndex = roomIndex;
        currentRoom = room;
        prevRoom = previousCurrentRoom;

        if(movingBackward)
        {
            lastprevRoom = currentRoomIndex > 0 ? roomHistory[currentRoomIndex - 1] : null;
        }
        else
        {
            lastprevRoom = currentRoomIndex > 1 ? roomHistory[currentRoomIndex - 2] : null;
        }

        for(int i = 0; i < roomHistory.Count; i++)
        {
            bool isCurrentOrAdjacent = Mathf.Abs(i - currentRoomIndex) <= 1;
            roomHistory[i].SetActive(isCurrentOrAdjacent);
        }
    }
}
