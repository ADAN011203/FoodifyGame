mergeInto(LibraryManager.library, {


  GetTokenFromLocalStorage: function() {
    var token = localStorage.getItem('game-token') || '';
    var bufferSize = lengthBytesUTF8(token) + 1;
    var buffer = _malloc(bufferSize);
    stringToUTF8(token, buffer, bufferSize);
    return buffer;
  },


  GetUserIdFromLocalStorage: function() {
    var userId = localStorage.getItem('game-user-id') || '0';
    var bufferSize = lengthBytesUTF8(userId) + 1;
    var buffer = _malloc(bufferSize);
    stringToUTF8(userId, buffer, bufferSize);
    return buffer;
  },


  SaveScoreToLocalStorage: function(score) {
    localStorage.setItem('game-last-score', score);
  }
});