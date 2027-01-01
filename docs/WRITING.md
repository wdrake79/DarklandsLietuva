# How to write a card

A guide for everybody who writes or changes a story of ours (`stories/`). The aim: a player should not notice where the 1992 game ends and our cards begin. The original
speaks to the player directly. It shows, it sounds, it smells, and then it asks what the party will do.

The numbers come from counting the English texts of the 1992 game (`MSGFILES`). No text of the original stands in this file: every example is from our own stories.

## The short version

1. **Begin with the senses.** Something is seen, heard, smelled or felt in the first sentence or two. Explanations come after it, or not at all.
2. **Say "you", and stay in the present.** "You press your faces into the mud." Not: "The party hid until they had passed."
3. **Let people act.** They growl, sob, slam down a cup, clutch a sleeve, drop a bucket. What they feel can be seen on them.
4. **Let the party feel it too.** Hearts hammer, hands shake, faces burn.
5. **Let people speak**, shortly and aloud. One or two lines are enough.
6. **End on something that happens**, not on a clever remark about it.
7. **Before a choice, end with "You..."**, and let each option say what is done.

## Measures

| | The 1992 game | Our cards |
|---|---|---|
| letters on a page | 270 on average, 599 at most | 150 to 350; never above 440 |
| words in a sentence | 11 on average | 8 to 13 on average; mix short and long |
| pages with an exclamation mark | 28 in 100 | 20 to 50 in 100 in one story |
| pages with somebody speaking | 39 in 100 | half or more is fine |
| letters in an option | 38 on average | up to about 55, so that it fits on one line |

`StoryTests.Writing.cs` checks the page length, the option's dots and the share of loud pages. The rest needs a reader.

## The opening

Ask: what would somebody standing there notice first?

| Not like this | Like this |
|---|---|
| The harvest failed, and then the winter came early. | A family kneels in a field that is as hard as stone, and digs for roots with bare hands. |
| A few chairs are gone already. The ravens have not noticed any difference. | The gate of Raven's Rest stands open, and snow has blown into the hall. Your steps echo. |
| The Marshal of the Order eats while he listens to you. | The Marshal of the Order tears the leg off a goose, and listens. |

Use more than the eyes. Wet fur, sawdust, herring, hot iron, a bell, a creaking hinge, the cold of a stone under the hand.

## The ending

This was the worst habit of our first stories: a page that told its tale and then stepped back to be witty about it. Cut such a sentence. If the page then ends too early,
end on a deed, a sound, a gesture or a spoken word.

| Not like this | Like this |
|---|---|
| For the next mile you keep meeting people with chairs. | Soon people are coming toward you from every side with empty carts. "Is there anything left?" they call. |
| You go on hearing that nothing for some days. | You lie there long after they have gone, and cannot look at one another. |
| He was always very correct about money. | Your purse lies beside you, neatly tied, with every penny in it. Only the blade is gone. |
| Perhaps they will think better of it another day. | You feel their eyes on your backs as you go. |

Signs of a wry ending: "which is not difficult", "if one may say so", "that is a kind of answer too", "nobody was surprised", a last sentence that begins with "It was" and explains, or a
joke that only the writer can hear. People in the story may joke. The teller does not.

Also avoid saying less than is meant ("It is not a good week to travel"). If it is terrible, show what is terrible.

## Voices

* Use the verb that fits: *barks, growls, whispers, stammers, sobs, roars*. Use plain *says* as well, or every page shouts.
* Exclamation marks belong to people who shout, to sudden danger ("Hoofs!") and to wonders. A quiet, sad page needs none.
* Name a member of the party where one of them acts: `$ChosenOneName` after a test or a choice of a person, `$LeaderName` anywhere. A pronoun needs its variable (`$he`, `$his`).
* Rumours in inns are one person talking. Let that person fear, boast or grieve: "My sister came here with nothing but her shirt."

## Choices

* The sentence before them leads in, and ends with "You..." The option goes on from there: "...lie down in the ditch until they are past."
* Say what is done, and where it helps with what: a saint, a potion, a skill, a sum ("...buy them a cow in the next village. (3 florins)").
* Never tell which choice is the right one. An outcome shows what it costs.

## Sources

* Where a chronicle, a song or a legend has words for the scene, let a person in the scene say them. Name the source in the first comment of the story file.
* What we translate from a chronicle is our own translation. Folk tales and books are retold in our own words.
* Say in that comment what is history, where the sources disagree, and what is invented.
* No text of the original game goes into the repository.

## When you revise an old card

* Change the words, not the facts: names, days, sums, places, directions and what a saint or a person knows must stay. Many of them are the only hint a player gets, for there are no quest markers.
* Keep every `$Name` that the page needs, and the meaning of each option.
* Do not solve a riddle that the story leaves open. Nobody in The Welded Blade says who the smith is.
* Where the project's owner has written the words, leave them. In The Welded Blade those are the cutler's knives, his grandfather's forge and "Watch him work".
* Read the page aloud. Then look at it on the screen, over its picture.

## Before you are done

- [ ] Does the first sentence show, sound or smell of something?
- [ ] Is it "you", and the present?
- [ ] Does somebody do something with hands, voice or face?
- [ ] Does the last sentence happen, rather than comment?
- [ ] Does a page with choices end in "You..."?
- [ ] Are all facts and hints still there?
- [ ] Is it short enough to read over the picture?
