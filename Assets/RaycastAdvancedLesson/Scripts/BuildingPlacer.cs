using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace RaycastAdvanced
{
    /// <summary>
    /// Практика 3.1 — Raycast + Scriptable Object.
    /// Клавіші 1/2/3 перемикають поточну будівлю, ЛКМ ставить її на поверхню
    /// (hit.point + орієнтація по hit.normal), ПКМ видаляє будівлю під курсором.
    /// </summary>
    public class BuildingPlacer : MonoBehaviour, IRaycastDemo
    {
        public BuildingData[] buildings;
        public BuildingData currentBuilding;

        public LayerMask buildableLayers;
        public float maxDistance = 100f;

        [Header("Resources")]
        public int startingMoney = 500;
        private int _money;

        [Header("UI")]
        public TMP_Text currentLabel;
        public TMP_Text moneyLabel;

        private readonly List<GameObject> placed = new List<GameObject>();
        private int totalSpent;
        private string lastMessage = "—";

        public string Title => "3.1 Будівництво: Raycast + Scriptable Object";
        public string Hint => "[1] House, [2] Tower, [3] Wall — вибрати будівлю. ЛКМ — поставити, ПКМ — видалити будівлю. [C] — знести все.";
        public string Status => $"Монети: {_money}   Поточна: {CurrentName}   Витрачено: {totalSpent}\n{lastMessage}";

        private string CurrentName => currentBuilding != null
            ? $"{currentBuilding.buildingName} ({currentBuilding.cost})"
            : "—";

        void OnEnable()
        {
            _money = startingMoney;
            totalSpent = 0;

            if (currentBuilding == null && buildings != null && buildings.Length > 0)
                currentBuilding = buildings[0];

            if (currentLabel != null) currentLabel.gameObject.SetActive(true);
            if (moneyLabel != null) moneyLabel.gameObject.SetActive(true);

            UpdateUI();
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) Select(0);
            if (Input.GetKeyDown(KeyCode.Alpha2)) Select(1);
            if (Input.GetKeyDown(KeyCode.Alpha3)) Select(2);

            if (Input.GetMouseButtonDown(0))
                PlaceBuilding();

            if (Input.GetMouseButtonDown(1))
                RemoveBuilding();

            if (Input.GetKeyDown(KeyCode.C))
                Clear();
        }

        void Select(int index)
        {
            if (buildings == null || index >= buildings.Length) return;
            currentBuilding = buildings[index];
            UpdateUI();
        }

        void PlaceBuilding()
        {
            if (Camera.main == null)
            {
                Debug.LogWarning("Не знайдено камеру з тегом MainCamera");
                return;
            }

            if (currentBuilding == null || currentBuilding.prefab == null)
            {
                Debug.LogWarning("Не обрано будівлю або не задано prefab у BuildingData");
                return;
            }

            if (_money < currentBuilding.cost)
            {
                lastMessage = "Недостатньо ресурсів";
                Debug.Log(lastMessage);
                UpdateUI();
                return;
            }

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, maxDistance, buildableLayers))
            {
                Vector3 pos = hit.point;
                Quaternion rot = Quaternion.FromToRotation(Vector3.up, hit.normal);

                GameObject instance = Instantiate(currentBuilding.prefab, pos, rot);
                placed.Add(instance);

                _money -= currentBuilding.cost;
                totalSpent += currentBuilding.cost;

                lastMessage = $"Збудовано {currentBuilding.buildingName} за {currentBuilding.cost}";
                Debug.Log(lastMessage);
                UpdateUI();
            }
            else
            {
                Debug.Log("ЛКМ: Raycast не влучив у buildableLayers");
            }
        }

        void RemoveBuilding()
        {
            if (Camera.main == null)
            {
                Debug.LogWarning("ПКМ: Camera.main == null");
                return;
            }

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit[] hits = Physics.RaycastAll(ray, maxDistance, ~0, QueryTriggerInteraction.Collide);

            Debug.Log($"ПКМ натиснуто. Влучень RaycastAll: {hits.Length}, об'єктів у placed: {placed.Count}");

            foreach (var hit in hits)
            {
                GameObject target = FindPlacedBuilding(hit.collider.gameObject);
                if (target != null)
                {
                    placed.Remove(target);
                    Destroy(target);

                    lastMessage = $"Видалено {target.name}";
                    Debug.Log(lastMessage);
                    UpdateUI();
                    return;
                }
            }

            lastMessage = "Під курсором немає будівлі з колайдером";
            Debug.Log(lastMessage);
            UpdateUI();
        }

        GameObject FindPlacedBuilding(GameObject hitObject)
        {
            Transform current = hitObject.transform;
            while (current != null)
            {
                if (placed.Contains(current.gameObject))
                    return current.gameObject;
                current = current.parent;
            }
            return null;
        }

        void UpdateUI()
        {
            if (currentLabel != null)
                currentLabel.text = "Будівля: " + CurrentName;

            if (moneyLabel != null)
                moneyLabel.text = $"Ресурси: {_money}";
        }

        void Clear()
        {
            foreach (var go in placed)
                if (go != null) Destroy(go);

            placed.Clear();
            totalSpent = 0;
            lastMessage = "Все знесено";
            UpdateUI();
        }

        void OnDisable()
        {
            Clear();
            if (currentLabel != null) currentLabel.gameObject.SetActive(false);
            if (moneyLabel != null) moneyLabel.gameObject.SetActive(false);
        }
    }
}