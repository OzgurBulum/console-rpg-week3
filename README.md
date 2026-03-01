# Console RPG Character System (Week 3 Closure)

## 🎯 Project Goal
A console-based RPG character management system to practice C# OOP, lists, validation, and JSON save/load.
This project is designed as a foundation for later Unity systems (characters, skills, quests, progression).

## ✅ Features

### Character
- Create character (Name, Age, Class, Stats)
- List / Delete characters
- Select active character

### Skills
- Add skill to active character
- Upgrade skill using SkillPoints
- Remove skill
- List skills

### Progression
- XP gain and Level Up
- Level up rewards (stats + skill points)

### Quests
- Take quest
- List quests
- Complete quest → XP reward → level up check

### Save / Load
- Save characters to JSON
- Load characters from JSON on startup

## 🎮 How to Use (Quick Flow)

1. Create a character
2. Select active character
3. Add skills and take quests
4. Complete a quest to gain XP
5. Save and exit
6. Restart app → Load works

## 🧠 What I Learned

- Defensive input handling with `TryParse` and range validation (refactored to `ReadIntInRange` helper)
- Avoiding repetitive null checks (refactored to `EnsureActiveCharacter` guard)
- Managing nested lists (Skills, Quests) safely with null protection
- JSON serialization/deserialization for persistence
- Clean code refactoring: DRY principle, helper functions, error handling
- Git workflow: branching, incremental commits, clean history

## 📂 Data File

The save file is created in the program working directory:
- File: `characters.json`

### Example JSON (snippet)
```json
[
  {
    "Id": 1,
    "Name": "TestWarrior",
    "Age": 25,
    "ClassType": "Savaşçı",
    "Level": 2,
    "Xp": 30,
    "Strength": 8,
    "Intelligence": 4,
    "Endurance": 7,
    "SkillPoints": 2,
    "Skills": [
      {
        "SkillName": "Sword Strike",
        "Power": 15
      }
    ],
    "Quests": [
      {
        "Id": 1,
        "Title": "Goblin Avı",
        "Description": "5 Goblin Öldür",
        "XpReward": 50,
        "IsCompleted": true
      }
    ]
  }
]
```

## 🧪 Tests / Scenarios Checked

- ✅ Invalid input (letters instead of numbers) → shows error and asks again
- ✅ Out-of-range choice → shows error and asks again
- ✅ No active character → warning and return
- ✅ Quest complete → XP added + level up check
- ✅ Save → close → reopen → load works
- ✅ Null safety: Skills/Quests lists protected against null
- ✅ ID collision prevented with proper nextId calculation

## ⚠️ Known Issues

No critical issues found. All core features working as expected.

## 🔜 Next Steps

- Improve menu UX (switch-case cleanup)
- Add more quest variety and rewards
- Prepare logic to be reusable in Unity project
- Port character/skill/quest systems to Unity

---

**Week 3 Refactor Summary:**
- Removed 49+ lines of repetitive code
- Added 2 helper functions (ReadIntInRange, EnsureActiveCharacter)
- Hardened Save/Load with comprehensive null safety
- Clean git history: 3 focused commits on refactor branch