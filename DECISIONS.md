# DECISIONS.md - Assignments 8 to 15

AI assistant used: Claude (the instructor allows AI). I lead, the AI helps. Each line: what I asked, what was wrong or unclear, what I changed and why. Dates are weeks of the course.

## Assignments 8-9 (GDD, Git, README)

W9  Asked the AI to help write the GDD "Pixel Hero" and the README. I chose the game idea, the scope (3 levels + boss) and the features myself; the AI helped with the structure of the document.

W9  Instructor allowed individual work with commits from several own accounts. I used two GitHub accounts: account A owns the repository, account B made the branch feature/readme and a pull request that A merged. I checked in GitHub Desktop that both commits and the merge are in the history.

## Assignment 10 (enemy AI)

W10  Asked for three enemies with a state machine (enum + switch): Patroller (Patrol, Alert, Chase, Return), Shooter (Idle, Aim, Cooldown, line of sight with Physics2D.RaycastAll) and Charger (Patrol, Windup, Charge, Recover). I chose the behaviors and the values; all numbers live in EnemyStats ScriptableObjects so I can tune without code.

W10  Boss fireballs did not hurt the hero. The cause was in the collision setup between the fireball trigger and the Health component, so I fixed the check in the Fireball script and tested it again in play mode.

## Assignment 11 (mobile build)

W11  Android build first failed: "Unsupported Input Handling". I switched Active Input Handling to Input System Package (New) and removed the old TextMesh Pro examples that used the old Input class.

W11  Build failed with "Win32 IO returned 112" (not enough disk space). I freed space and deleted the Gradle caches before building again. Asset import also crashed with an out-of-memory error, so I closed other programs and set the import worker count to 1.

W11  On the phone only half of the level was visible. The AI proposed a CameraFollow script; I tested it on the phone and kept it. Later the camera shake was merged into the same script.

## Assignment 12 (audio and credits)

W12  Built an AudioMixer GameMix (Music, SFX, UI) with exposed volume parameters. Sliders use Log10 to convert 0-1 to decibels, so the volume feels natural. Two snapshots (Normal, Paused) lower the music when the game is paused. Music crossfades with two AudioSources.

W12  I asked the AI to remove the music files without a known source to save time. It refused and told me to credit the sources. I found the author and license (Cyber Core by oglsdl, CC0, and a Pixabay track) and wrote the credits in README and assets_notes.txt.

## Assignment 13 (game feel and performance)

W13  Added hit sparks (Particle System), a HitFlash Shader Graph, a URP Volume (Bloom, Vignette), camera shake and a short hit stop (WaitForSecondsRealtime so it works while time is slowed). An FX ON/OFF button shows the difference.

W13  Unity Remote runs the game on the PC and only streams it to the phone, so FPS from it is not the phone's FPS. I did not have an Android phone then, so I measured in the Editor and wrote this honestly in my submission.

## Assignment 14-15 (release sprint)

W14  Decided myself: package name com.nazerke.pixelhero, IL2CPP + ARM64, Min API 24. The keystore is created outside the project folder and *.keystore, *.jks, *.aab are in .gitignore so it never reaches the public repo.

W14  Asked the AI for object pooling of bullets, fireballs and hit sparks. It wrote one generic Pools class with ObjectPool. I had to change the HitSparks prefab Stop Action from Destroy to None, otherwise a particle would destroy itself while still owned by the pool. The pool is cleared on every scene load because old pooled objects die with the scene.

W14  The first Profiler frame I picked (frame 4017) was a loading spike (730 ms in UpdatePreloading), not a shooting frame. I added a temporary test (hold T = 30 shots/s) and compared frames that really shoot. Shooter.Update GC Alloc: 160 B before, 32 B after pooling. I did not claim a time improvement because Editor timings jump.

W14  Pools gave "Destroy may not be called from edit mode" when stopping Play. Fixed actionOnDestroy with an Application.isPlaying check.

W14  Localization with Unity Localization (kk / ru / en), one string table UI. My own buttons switch the language and the choice is saved with PlayerPrefs. Kazakh letters show correctly in the current font, so I did not create a separate font asset. I will re-check on the phone build.

W14  Ads: AdMob plugin with Google test IDs only (ca-app-pub-3940256099942544...). The reward (+1 life) is given only inside the Show(reward) callback, so closing the ad early gives nothing. Interstitial only between levels, at most once per 3 minutes (the rewarded ad also resets that timer). Banner only in menus.

W14  My Die() reloaded the scene at once, so there was no place for a rewarded button. Added a DeathScreen with Restart / Menu / +1 life (ad). One revive per try; if the player fell into a pit he returns to the start. In the Editor the button revives directly because ads do not run there.

W15  Unity Remote cannot show ads, so the final check is an APK on an Android phone.

W15  Build failed with "Can not sign the application". Unity did not keep the keystore passwords, so I entered the password and alias again in Publishing Settings and built again.

W15  The privacy policy page gave 404 on GitHub Pages. The address must be nazerke-demeu.github.io/PlatformerGame/privacy.html and the file must be in /docs on the main branch. The policy says only what the game does: AdMob, local save, no analytics. The store Data safety answers match it.

W15  First store screenshots from the Editor were small and showed the FPS counter, the FX button and the Unity language menu. I decided to take real 1920x1080 screenshots with a small F12 script and hide the debug UI.
