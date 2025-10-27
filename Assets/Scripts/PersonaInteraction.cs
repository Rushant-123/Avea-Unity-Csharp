// using UnityEngine;

// public class PlayerInteraction : MonoBehaviour
// {
//     private NPCDialogue currentNPCDialogue;

//     void Update()
//     {
//         // Press Space to start dialogue when in range
//         if (currentNPCDialogue != null && Input.GetKeyDown(KeyCode.Space))
//         {
//             Vector3 playerPos = transform.position;
//             currentNPCDialogue.TriggerDialogue(playerPos);
//         }
//     }

//     void OnTriggerEnter2D(Collider2D other)
//     {
//         if (other.CompareTag("NPC"))
//             currentNPCDialogue = other.GetComponent<NPCDialogue>();
//     }

//     void OnTriggerExit2D(Collider2D other)
//     {
//         if (other.CompareTag("NPC") && currentNPCDialogue != null)
//         {
//             currentNPCDialogue.EndDialogue();
//             currentNPCDialogue = null;
//         }
//     }
// }
