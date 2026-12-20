## 3.5.6
* Support for 1.1
* Fix: If the game removed a context command, the config file would not load.

## 3.5.5
* Fix: Previous update caused new installs to crash when creating the default config.

## 3.5.4
* Removed some old conversion code that could be causing issues in some cases.

## 3.5.3
* Added in hotkeys for missed menu commands in 1.0
* Added in hotkeys for popular mods.
* Added "description" to the config file to help identifying the "magic" numbers for some menu commands.

## 3.5.2
* Added the "Split Stacks Confirm" to the docs and the default config.
    * Thank you to Steam user Skrypt for reporting this.

## 3.5.0
* v0.8.6 compatibility
* Removed positional mode.
* Configs will automatically be changed to write any missing settings from older files.

## 3.3.0
* v0.8.5 compatible.

## 3.3.0
* Moved config file directory.

## 3.2.0
* .8 compatible.

## 3.1.0
* Simplified enabling modes with a single setting.
* Supports upgrading the configuration schema.
* Added every context menu command in the config with unbound items set to KeyCode.None.
* Highlights the hotkey on the menu items.

## 3.0.0
* Supports Command Binding.

## 2.0.0

* Added list for commands that must have a modifier.  Defaults to destructive items.

* Improved the command parsing.  Now avoids invisible cached commands.
