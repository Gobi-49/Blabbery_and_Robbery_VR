using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;

public class Backpack : MonoBehaviour
{
    public int itemsValue = 0;
    public Action<int> onValueChanged;

    private readonly Dictionary<GameObject, Coroutine> pending = new();

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Item")) return;
        if (pending.ContainsKey(other.gameObject)) return;

        var co = StartCoroutine(WaitForDropThenConsume(other.gameObject));
        pending.Add(other.gameObject, co);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Item")) return;

        if (pending.TryGetValue(other.gameObject, out var co))
        {
            StopCoroutine(co);
            pending.Remove(other.gameObject);
        }
    }

    private IEnumerator WaitForDropThenConsume(GameObject obj)
    {
        var itemCol = obj.GetComponent<Collider>();
        var interactable = obj.GetComponent<Interactable>();
        var backpackTrigger = GetComponent<Collider>();

        // Wait until it's no longer attached to a hand (i.e., you dropped it)
        if (interactable != null)
        {
            while (interactable.attachedToHand != null)
                yield return null;
        }

        // Make sure it's still in the backpack trigger when released
        if (obj == null || itemCol == null || backpackTrigger == null)
            yield break;

        if (!itemCol.bounds.Intersects(backpackTrigger.bounds))
        {
            pending.Remove(obj);
            yield break;
        }

        // (Optional) wait 1 frame if you still need SteamVR to settle
        yield return null;

        var item = obj.GetComponent<Item>();
        if (item != null)
        {
            itemsValue += item.value;
            onValueChanged?.Invoke(itemsValue);
        }

        pending.Remove(obj);
        Destroy(obj);
    }

}
