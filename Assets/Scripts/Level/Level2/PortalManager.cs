using System.Collections.Generic;
using UnityEngine;

public class PortalManager : MonoBehaviour
{
    [SerializeField] private float teleportCooldown;

    public static PortalManager Instance { get; private set; }

    private List<GameObject> _portals = new();
    private float _currentCooldown;

    private void Update()
    {
        if (_currentCooldown >= 0f)
        {
            _currentCooldown -= Time.deltaTime;
        }
    }

    private void Awake()
    {
        if (Instance)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            GameObject portalObject = transform.GetChild(i).gameObject;
            if (portalObject.TryGetComponent(out PortalObject portal))
            {
                _portals.Add(portalObject);
            }
        }
    }

    public void DoTeleport(GameObject portalSource, GameObject player)
    {
        if (_currentCooldown > 0f)
        {
            print("On cooldown");
            return;
        }

        if (_portals.Count <= 0)
        {
            print("No portals");
            return;
        }

        if (!_portals.Contains(portalSource))
        {
            print("This portal is not registered");
            return;
        }

        int sourceIdx = _portals.IndexOf(portalSource);

        while (true)
        {
            int index = Random.Range(0, _portals.Count);
            if (index == sourceIdx) continue;

            _currentCooldown = teleportCooldown;
            Vector3 portalPos = _portals[index].transform.position;

            if (player.TryGetComponent(out PlayerTeleport teleport))
            {
                teleport.DoTeleport(portalPos);
            }

            return;
        }
    }
}
