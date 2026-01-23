# WHAT EACH FILE CONTAINS

- Alea -> For Fuzz function, important for calculating Interval
- Analysis -> Basic statistics for recall accuracy (score/total) and average difficulty of a card
- DBTest -> Temporary file-system db, just remove once DB is implemented
- FSRS -> What you will use for the program. Just call fsrs.Next() when the user reviews a card, fsrs.Repeat() if the user wants to repeat the card
- Models -> enums and classes
- Parameters -> The core of FSRS, contains all the computations
- Program -> Sample program
- Scheduler -> Uses Parameters to compute the schedule of the card
- SchedulerBasic -> The specific scheduler to be used if Parameters.EnableShortTerm is true
- SchedulerLongterm -> The default scheduler configuration
- Weights -> Weights used by Parameters (currently using Jom's weights)

# TODO
1. Integrate FSRS to web app
2. Include more analysis functions
