using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using StarterAssets;
using TMPro;
using System.Reflection;
using System.Runtime.CompilerServices;

public class Inventory : MonoBehaviour
{
    
    [Header("Items")]
    public ItemsSO woodItem;
    public ItemsSO axeItem;

    [Header("References")]
    public GameObject hotbarObj;
    public GameObject inventorySlotParrent;
    public GameObject container;
    public Image dragIcon;
    
    [Header("Pickup Settings")]
    public float pickupRange = 3f;
    public Material highlightMaterial;
    public Material originalMaterial;

    private int equippedHotbarIndex = 0; // Aktualnie wybrany slot (0-5)
    public float equippedOpacity = 0.9f;
    public float normalOpacity = 0.4f;
    
    // Zmienne prywatne
    private Renderer lookedAtRenderer = null; // Obiekt na który patrzymy

    private List<Slot> inventorySlots = new List<Slot>();
    private List<Slot> hotbarSlots = new List<Slot>();
    private List<Slot> allSlots = new List<Slot>();

    private Slot draggedSlot = null;
    private bool isDragging = false;
    private StarterAssetsInputs playerInputs;
    public Transform hand;
    private GameObject currentHandItem;

    // Crafting
    public List<Recipe> allRecipes = new List<Recipe>();
    public Transform craftingGrid;
    public GameObject craftingButtonPrefab;
    public GameObject itemNeededUIprefab;

    // Inventory
    public static Inventory instance;

    [Header("Description UI")]
    public GameObject itemDescriptionParent;
    public Image itemDescriptionImage;
    public TextMeshProUGUI descriptionItemNameTxt;
    public TextMeshProUGUI itemDescriptionTxt;
    
    // Zmienne do optymalizacji i fixów UI
    private ItemsSO lastHoveredItem = null;
    private bool ignoreInputAfterOpen = false; // Blokada opisu po otwarciu

    private void Awake()
    {
        instance = this;

        // Pobieramy wszystkie sloty z Inventory i Hotbara
        inventorySlots.AddRange(inventorySlotParrent.GetComponentsInChildren<Slot>());
        hotbarSlots.AddRange(hotbarObj.GetComponentsInChildren<Slot>());

        allSlots.AddRange(inventorySlots);
        allSlots.AddRange(hotbarSlots);
        PopulateCraftingGrid();

        // Szukamy skryptu gracza (do blokowania kamery)
        GameObject playerObj = GameObject.Find("PlayerCapsule");
        if(playerObj != null)
        {
            playerInputs = playerObj.GetComponent<StarterAssetsInputs>();
        }
        
        // Ukrywamy UI na start gry
        if (dragIcon != null) dragIcon.gameObject.SetActive(false);
        if (container != null) container.SetActive(false);
        if (itemDescriptionParent != null) itemDescriptionParent.SetActive(false);
    }
    
    void Update()
    {
        // 1. Otwieranie / Zamykanie Ekwipunku (TAB)
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            bool isOpen = !container.activeInHierarchy;
            container.SetActive(isOpen);

            // Odblokuj/Zablokuj kursor
            Cursor.lockState = isOpen ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = isOpen;

            // Zablokuj/Odblokuj obracanie kamery gracza
            if (playerInputs != null)
            {
                playerInputs.cursorLocked = !isOpen;       
                playerInputs.cursorInputForLook = !isOpen; 
                if (isOpen) playerInputs.look = Vector2.zero;
            }

            if (isOpen)
            {
                // Włączamy blokadę opisu, żeby nie wyskoczył od razu po otwarciu
                ignoreInputAfterOpen = true;
            }
            else
            {
                // Zamykanie: Sprzątamy po sobie (anuluj drag & drop)
                if (isDragging)
                {
                    isDragging = false;
                    draggedSlot = null;
                    if (dragIcon != null) dragIcon.gameObject.SetActive(false);
                }

                // Czyścimy pamięć ostatniego przedmiotu i ukrywamy opis
                lastHoveredItem = null;
                if(itemDescriptionParent != null) itemDescriptionParent.SetActive(false);

                // Resetujemy stan slotów i blokadę
                ResetAllSlotsHover();
                ignoreInputAfterOpen = false;
            }
        }

        // 2. Debug: Dodawanie przedmiotów (Q/R)
        if (Input.GetKeyDown(KeyCode.Q)) AddItem(woodItem, 3);
        if (Input.GetKeyDown(KeyCode.R)) AddItem(axeItem, 1);

        // 3. Wywołanie logiki gry
        DetectLookedAtItem();       // Podświetlanie przedmiotów w świecie
        Pickup();                   // Podnoszenie (E)

        // Obsługa Drag & Drop tylko gdy okno otwarte
        if (container.activeInHierarchy)
        {
            StartDrag();
            UpdateDragItemPosition();
            EndDrag();
        }

        // Obsługa Hotbara
        HandleHotBarSelection();    // Wybór slotu (1-6)
        HandleDropEquippedItem();   // Wyrzucanie (G)
        UpdateHotbarOpacity();      // Przezroczystość aktywnego slotu

        // Aktualizacja okienka z opisem
        UpdateItemDescription();
    }

    // Funkcja publiczna dla PauseManagera (zamyka eq pod ESC)
    public void ForceCloseInventory()
    {
        if (container.activeInHierarchy)
        {
            container.SetActive(false);
            
            // Przywracamy kursor i sterowanie
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            if (playerInputs != null)
            {
                playerInputs.cursorLocked = true;
                playerInputs.cursorInputForLook = true;
            }

            // Anulujemy przenoszenie
            if (isDragging)
            {
                isDragging = false;
                draggedSlot = null;
                if (dragIcon != null) dragIcon.gameObject.SetActive(false);
            }

            // Sprzątamy UI
            if(itemDescriptionParent != null) itemDescriptionParent.SetActive(false);
            ResetAllSlotsHover();
            ignoreInputAfterOpen = false;
        }
    }

    // Zarządza wyświetlaniem okienka z opisem przedmiotu
    private void UpdateItemDescription()
    {
        if (itemDescriptionParent == null) return;

        // Jeśli blokada aktywna (otwarcie EQ), czekamy na ruch myszki
        if (ignoreInputAfterOpen)
        {
            bool mouseMoving = Mathf.Abs(Input.GetAxis("Mouse X")) > 0.01f || Mathf.Abs(Input.GetAxis("Mouse Y")) > 0.01f;
            if (mouseMoving) ignoreInputAfterOpen = false; // Ruszył -> zdejmij blokadę
            else return; // Nie ruszył -> nie pokazuj opisu
        }

        Slot hoveredSlot = GetHoveredSlot();
        ItemsSO currentHoveredItem = (hoveredSlot != null) ? hoveredSlot.GetItem() : null;

        // Optymalizacja: jeśli to ten sam przedmiot co klatkę temu, nic nie rób
        if (currentHoveredItem == lastHoveredItem) return;
        lastHoveredItem = currentHoveredItem;

        // Jeśli najechaliśmy na przedmiot -> Pokaż opis
        if(hoveredSlot != null)
        {
            ItemsSO hoveredItem = hoveredSlot.GetItem();
            if(hoveredItem != null)
            {
                itemDescriptionParent.SetActive(true);
                itemDescriptionImage.sprite = hoveredItem.icon;
                itemDescriptionTxt.text = hoveredItem.description;
                descriptionItemNameTxt.text = hoveredItem.name;
                return;
            }
        }
        // Jeśli zjechaliśmy na puste -> Ukryj opis
        itemDescriptionParent.SetActive(false);
    }

    // Rozpoczęcie przeciągania (LPM)
    private void StartDrag()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Slot hovered = GetHoveredSlot();

            if(hovered != null && hovered.HasItem())
            {
                // Konfiguracja "Duszka" (ikony pod myszką)
                dragIcon.color = new Color(1, 1, 1, 0.8f);

                // FIX: Wyłączamy blokowanie myszki przez ikonę (CanvasGroup)
                if (dragIcon.GetComponent<CanvasGroup>() == null)
                {
                    var cg = dragIcon.gameObject.AddComponent<CanvasGroup>();
                    cg.blocksRaycasts = false; 
                }
                else
                {
                    dragIcon.GetComponent<CanvasGroup>().blocksRaycasts = false; 
                }

                draggedSlot = hovered;
                isDragging = true;

                dragIcon.sprite = hovered.GetItem().icon;
                dragIcon.enabled = true;
                dragIcon.gameObject.SetActive(true); 
            }
        }
    }

    // Zakończenie przeciągania (Puszczenie LPM)
    private void EndDrag()
    {
        if(Input.GetMouseButtonUp(0))
        {
            Slot hovered = GetHoveredSlot();

            // Jeśli coś przenieśliśmy na inny slot -> wykonaj drop
            if (isDragging && hovered != null)
            {
                HandleDrop(draggedSlot, hovered);
            }

            // Sprzątanie po drag & drop
            dragIcon.enabled = false;
            dragIcon.gameObject.SetActive(false); 
            draggedSlot = null;
            isDragging = false;

            if (!container.activeInHierarchy && playerInputs != null)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                playerInputs.cursorLocked = true;
                playerInputs.cursorInputForLook = true;
            }

            // FIX: Resetujemy stan wszystkich slotów (odkleszczanie)
            ResetAllSlotsHover();
        }
    }

    // Aktualizacja pozycji ikony (podążanie za myszką)
    private void UpdateDragItemPosition()
    {
        if (isDragging)
        {
            dragIcon.transform.position = Input.mousePosition;
        }
    }

    // Dodawanie przedmiotu do ekwipunku (logika stackowania)
    public void AddItem(ItemsSO itemToAdd, int amount)
    {
        int remaining = amount;

        // 1. Najpierw szukamy slotów z tym samym przedmiotem (stackowanie)
        foreach(Slot slot in allSlots)
        {
            if(slot.HasItem() && slot.GetItem() == itemToAdd)
            {
                int currentAmount = slot.GetAmount();
                int maxStack = itemToAdd.maxStackSize;

                if(currentAmount < maxStack)
                {
                    int spaceLeft = maxStack - currentAmount;
                    int amountToAdd = Mathf.Min(spaceLeft, remaining);

                    slot.SetItem(itemToAdd, currentAmount + amountToAdd);
                    remaining -= amountToAdd;

                    if (remaining <= 0) 
                    {
                        PopulateCraftingGrid();
                        return; // Wszystko dodane
                    }
                }
            }
        }
        // 2. Jeśli zostało, szukamy pustych slotów
        foreach(Slot slot in allSlots)
        {
            if(!slot.HasItem())
            {
                int amountToPlace = Mathf.Min(itemToAdd.maxStackSize, remaining);
                slot.SetItem(itemToAdd, amountToPlace);
                remaining -= amountToPlace;

                if (remaining <= 0) 
                    {
                        PopulateCraftingGrid();
                        return; // Wszystko dodane
                    }
            }
        }
        if (remaining > 0)
        {
            Debug.Log("Inventory full");
        }

        PopulateCraftingGrid();

        }

    // Zwraca slot, nad którym jest myszka
    private Slot GetHoveredSlot()
    {
        foreach(Slot s in allSlots)
        {
            if(s.hovering) return s;
        }
        return null;
    }

    // Logika zamiany/stackowania przedmiotów przy upuszczeniu
    private void HandleDrop(Slot from, Slot to)
    {
        if (from == to) return; // Upuściliśmy na ten sam slot

        // Stackowanie (jeśli upuszczamy ten sam przedmiot)
        if (to.HasItem() && to.GetItem() == from.GetItem())
        {
            int max = to.GetItem().maxStackSize;
            int space = max - to.GetAmount();

            if(space > 0)
            {
                int move = Mathf.Min(space, from.GetAmount());
                to.SetItem(to.GetItem(), to.GetAmount() + move);
                from.SetItem(from.GetItem(), from.GetAmount() - move);

                if(from.GetAmount() <= 0) from.ClearSlot();
                return; 
            }
        }

        // Zamiana miejscami (jeśli upuszczamy na inny przedmiot)
        if(to.HasItem())
        {
            ItemsSO tempItem = to.GetItem();
            int tempAmount = to.GetAmount();

            to.SetItem(from.GetItem(), from.GetAmount());
            from.SetItem(tempItem, tempAmount);
            return;
        }

        // Przeniesienie na pusty slot
        to.SetItem(from.GetItem(), from.GetAmount());
        from.ClearSlot();
    }

    // Podnoszenie przedmiotów ze świata (klawisz E)
    private void Pickup()
    {
        if (container.activeInHierarchy) return; // Nie podnoś jak eq otwarte

        if(lookedAtRenderer != null && Input.GetKeyDown(KeyCode.E))
        {
            Item foundItem = lookedAtRenderer.GetComponent<Item>();
            if(foundItem != null)
            {
                AddItem(foundItem.item, foundItem.amount);
                Destroy(foundItem.gameObject); // Usuń ze świata
                EquipHandItem(); // Odśwież model w ręce
            }
        }
    }

    // Raycast do podświetlania przedmiotów w świecie (zmiana materiału)
    private void DetectLookedAtItem()
    {
        // Reset poprzedniego podświetlenia
        if(lookedAtRenderer != null)
        {
            lookedAtRenderer.material = originalMaterial;
            lookedAtRenderer = null;
            originalMaterial = null;
        }

        // Strzał promieniem z kamery
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        if(Physics.Raycast(ray, out RaycastHit hit, pickupRange))
        {
            Item foundItem = hit.collider.GetComponent<Item>();
            if(foundItem != null)
            {
                Renderer rend = foundItem.GetComponent<Renderer>();
                if(rend != null)
                {
                    // Podmiana materiału na highlight
                    originalMaterial = rend.material;
                    rend.material = highlightMaterial;
                    lookedAtRenderer = rend;
                }
            }
        }
    }

    // Aktualizuje przezroczystość slotów hotbara (aktywny vs nieaktywny)
    private void UpdateHotbarOpacity()
    {
        for(int i = 0; i < hotbarSlots.Count; i++)
        {
            Image icon = hotbarSlots[i].GetComponent<Image>();
            if(icon !=null)
            {
                icon.color = (i == equippedHotbarIndex) ? new Color(1, 1, 1, equippedOpacity) : new Color(1, 1, 1, normalOpacity);
            }
        }
    }

    // Wybór slotu hotbara klawiszami 1-6
    private void HandleHotBarSelection()
    {
        for(int i = 0; i < 6; i++)
        {
            if(Input.GetKeyDown((i + 1).ToString()))
            {
                equippedHotbarIndex = i;
                UpdateHotbarOpacity();
                EquipHandItem();
            }
        }
    }

    // Wyrzucanie przedmiotu z ręki (G)
    private void HandleDropEquippedItem()
    {
        if(!Input.GetKeyDown(KeyCode.G)) return;

        Slot equippedSlot = hotbarSlots[equippedHotbarIndex];
        if (!equippedSlot.HasItem()) return;

        ItemsSO itemSO = equippedSlot.GetItem();
        GameObject prefab = itemSO.itemPrefab; // Prefab do spawnowania w świecie

        if(prefab == null) return;

        // Spawnowanie przedmiotu przed graczem
        GameObject dropped = Instantiate(prefab, Camera.main.transform.position + Camera.main.transform.forward, Quaternion.identity);

        // Przypisanie danych do wyrzuconego obiektu
        Item item = dropped.GetComponent<Item>();
        item.item = itemSO;
        item.amount = equippedSlot.GetAmount();

        equippedSlot.ClearSlot();
        EquipHandItem();
        PopulateCraftingGrid();
    }

    // Instancjonowanie modelu przedmiotu w ręce gracza
    private void EquipHandItem()
    {
        if(currentHandItem != null) Destroy(currentHandItem);

        Slot equippedSlot = hotbarSlots[equippedHotbarIndex];
        if(!equippedSlot.HasItem()) return;

        ItemsSO item = equippedSlot.GetItem();
        if(item.handItemPrefab == null) return;

        currentHandItem = Instantiate(item.handItemPrefab, hand);
        currentHandItem.transform.localPosition = Vector3.zero;
        currentHandItem.transform.localRotation = Quaternion.identity;
    }

    // Pomocnicza: Resetuje stan 'hovering' we wszystkich slotach
    private void ResetAllSlotsHover()
    {
        foreach(Slot slot in allSlots)
        {
            slot.hovering = false;
        }
    }

    private void PopulateCraftingGrid()
    {
        for(int i = craftingGrid.childCount - 1; i >= 0; i--)
        {
            craftingGrid.GetChild(i).gameObject.SetActive(false);
            Destroy(craftingGrid.GetChild(i).gameObject);
        }
        foreach(Recipe recipe in allRecipes)
        {
            GameObject btnObj = Instantiate(craftingButtonPrefab, craftingGrid);

            Image img = btnObj.transform.GetChild(0).GetComponent<Image>();
            img.sprite = recipe.result.icon;

            Button btn = btnObj.GetComponent<Button>();

            btn.interactable = CanCraft(recipe);
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => Craft(recipe));

            foreach(Ingredient ingredient in recipe.ingredients)
            {
                GameObject neededItem = Instantiate(itemNeededUIprefab, btnObj.transform.GetChild(1));
                neededItem.GetComponent<Image>().sprite = ingredient.item.icon;
                neededItem.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "x" + ingredient.amount.ToString();
            }
        }
        
    }

    public void Craft(Recipe recipe)
    {
        if(!CanCraft(recipe))
        {
            return;
        }

        ConsumeIngredients(recipe);
        AddItem(recipe.result, recipe.resultAmount);

        PopulateCraftingGrid();
    }

    private void ConsumeIngredients(Recipe recipe)
    {
        foreach(Ingredient ingredient in recipe.ingredients)
        {
            int remaining = ingredient.amount;

            foreach(Slot slot in allSlots)
            {
                if(!slot.HasItem()) continue;
                if(slot.GetItem() != ingredient.item) continue;

                int take = Mathf.Min(slot.GetAmount(), remaining);
                slot.SetItem(slot.GetItem(), slot.GetAmount() - take);

                if(slot.GetAmount() <= 0)
                    slot.ClearSlot();

                remaining -= take;
                if (remaining <= 0)
                    break;
            }
        }
    }

    public bool CanCraft(Recipe recipe)
    {
        foreach(Ingredient ingredient in recipe.ingredients)
        {
            int totalFound = 0;

            foreach(Slot slot in allSlots)
            {
                if(slot.HasItem() && slot.GetItem() == ingredient.item)
                {
                    totalFound += slot.GetAmount();
                }
            }

            if(totalFound < ingredient.amount)
                return false;
            
        }
        return true;
    }

    public void ConsumeEquippedItem(int amount = 1)
    {
        Slot equippedSlot = hotbarSlots[equippedHotbarIndex];

        if(!equippedSlot.HasItem()) return;

        int newAmount = equippedSlot.GetAmount() - amount;

        if (newAmount <= 0)
        {
            equippedSlot.ClearSlot();
        }
        else
        {
            equippedSlot.SetItem(equippedSlot.GetItem(), newAmount);
        }
    }
}