using UnityEngine;
using UnityEngine.AI;
using TMPro;

public class AgentController : MonoBehaviour
{
    private NavMeshAgent agent;
    public TextMeshProUGUI dashboardText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Automatically grabs the NavMeshAgent brain from the Capsule
        agent = GetComponent<NavMeshAgent>();
        dashboardText.text = "System Ready: Awaiting Orchestrator Command";
    }

    // Update is called once per frame
    void Update()
    {
        // Listens for a Left Mouse Button click
        if (Input.GetMouseButtonDown(0))
        {
            // Shoots an invisible laser (raycast) from your mouse cursor into the 3D world
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            // If the laser hits the floor, tell the agent to travel to that exact coordinate
            if (Physics.Raycast(ray, out hit))
            {
                agent.SetDestination(hit.point);
                dashboardText.text = "Routing Agent to Coordinates...";
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("ValidData"))
        {
            Destroy(other.gameObject);
            // Using rich text <color> tags to make the UI look professional
            dashboardText.text = "<color=green>Evidence Validated:</color> Clean context added to pipeline.";
        }
        else if (other.gameObject.CompareTag("Hallucination"))
        {
            Destroy(other.gameObject);
            dashboardText.text = "<color=red>Hallucination Detected:</color> Node rejected from pipeline.";
        }
    }
}
