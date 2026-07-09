mergeInto(LibraryManager.library, {
    SendPartClick: function(id) {
        dispatchReactUnityEvent("partClicked", UTF8ToString(id));
    }
});