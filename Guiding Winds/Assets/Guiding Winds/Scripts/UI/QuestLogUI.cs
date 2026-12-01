using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Assets.Guiding_Winds.Scripts.Systems.Quests;
using System.Linq;
using Assets.Guiding_Winds.Scripts.Systems;

public class QuestLogUI : MonoBehaviour
{
    [Header("Quest Log UI Elements")]

    [SerializeField] private GameObject ContentParent;
    [SerializeField] private QuestLogScrollingList QuestLogScrollingList;
    [SerializeField] private TextMeshProUGUI QuestNameText;
    [SerializeField] private TextMeshProUGUI QuestDescriptionText;
    [SerializeField] private TextMeshProUGUI QuestStatusText;
    [SerializeField] private TextMeshProUGUI RepRewardText;
    [SerializeField] private TextMeshProUGUI RepRequirementText;
    [SerializeField] private TextMeshProUGUI QuestRequirementsText;

    private Button FirstSelectedButton;

    private void OnEnable()
    {
        GameEventsManager.Instance.QuestEvents.OnQuestStateChange += QuestStateChange;
    }

    private void OnDisable()
    {
        GameEventsManager.Instance.QuestEvents.OnQuestStateChange -= QuestStateChange;
    }

    private void SetQuestLogInfo(Quest quest)
    {   
        // basic info
        QuestNameText.text = quest.info.DisplayName;
        QuestDescriptionText.text = quest.info.Description;
        QuestStatusText.text = "Placeholder";
        RepRewardText.text = quest.info.RepReward.ToString() + " Reputation"; 
        RepRequirementText.text = "Reputation: " + quest.info.RepStatus.ToString();
        QuestRequirementsText.text = string.Join("\n", quest.info.PreRequisiteQuests.Select(q => q.DisplayName)); 
    }

    private void QuestStateChange(Quest quest)
    {
        QuestLogButton button = QuestLogScrollingList.CreateButtonIfNotExists(quest, () => SetQuestLogInfo(quest));
        if (FirstSelectedButton == null)
        {
            FirstSelectedButton = button.GetComponent<Button>();
            FirstSelectedButton.Select();
        }
    }


}
