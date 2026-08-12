# CiteGuard-RAG Visualizer 🛡️🧠

An interactive, 3D agentic simulation of a validation-centered Retrieval-Augmented Generation (RAG) pipeline. 

This project serves as a technical digital-twin for the **CiteGuard-RAG** framework (*A Validation-Centered Framework for Evidence-Grounded Legal Question Answering*). Built in Unity, it visualizes the high-level system architecture of autonomous data retrieval, evidence grounding, and hallucination rejection through a real-time, top-down Orchestrator perspective. 

By modeling data nodes as physical entities and the retrieval mechanism as an autonomous AI agent, this simulation bridges theoretical applied AI research with observable software engineering.

## ⚙️ Core Features

* **Agentic Pathfinding (AI Navigation):** Utilizes Unity's modern NavMesh architecture to simulate an autonomous retrieval agent navigating a complex "data center" (legal database) to process queries.
* **Real-Time Validation Logic:** Implements an interactive filtering pipeline. The agent autonomously interacts with data nodes, running physical trigger-based logic to accept verified legal evidence and dynamically reject detected hallucinations.
* **Orchestrator Terminal UI:** Features a persistent, anchor-locked terminal dashboard built with TextMeshPro. It visualizes the pipeline's reasoning in real-time, outputting rich-text logs of the agent's validation decisions.
* **Visual Polish:** Employs an orthographic isometric camera for a blueprint-style systems view, complete with dynamic Trail Renderers to map the agent's algorithmic routing history.

## 🛠️ Technical Stack

* **Engine:** Unity 6
* **Language:** C#
* **AI/Pathfinding:** Unity AI Navigation Package (`NavMeshSurface`, `NavMeshAgent`)
* **UI/UX:** TextMeshPro (Dynamic RectTransform anchoring, rich-text formatting)
* **Physics:** Kinematic Rigidbody collision detection

## 🚀 How It Works

1. **The Environment:** The simulation maps a legal database as a physical grid populated by server obstacles and data nodes.
2. **The Nodes:** 
   * 🟢 **Green Spheres (`ValidData`):** Represent clean, verified legal context.
   * 🔴 **Red Spheres (`Hallucination`):** Represent corrupted or unverified data that must be filtered out to prevent model hallucination.
3. **The Execution:** The user acts as the Orchestrator, dispatching coordinates to the agent. Upon collision, the agent's C# logic evaluates the node's tag, updates the terminal with the validation result, and modifies the environment accordingly.

## 📥 Installation & Setup

To run this simulation locally:

1. Clone this repository to your local machine:
   ```bash
   git clone https://github.com/sum1tbarua/CiteGuard-RAG-Visualizer.git
2. Open Unity Hub and click Add project from disk. Select the cloned folder.
3. Ensure you are using Unity 6 (or a compatible modern version).
4. Open the SampleScene in the Assets/Scenes folder.
5. Press Play in the Unity Editor to interact with the Orchestrator dashboard.

### Developed to demonstrate proficiency in applied AI systems design, C# scripting, and interactive software architecture.