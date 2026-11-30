mergeInto(LibraryManager.library, {
  NativeShell_SaveScore: function (score) {
    if (typeof AndroidShell !== "undefined") AndroidShell.saveScore(String(score));
  },
  NativeShell_Share: function (score) {
    if (typeof AndroidShell !== "undefined") AndroidShell.share(String(score));
  },
  NativeShell_Vibrate: function () {
    if (typeof AndroidShell !== "undefined") AndroidShell.vibrate();
  }
});
