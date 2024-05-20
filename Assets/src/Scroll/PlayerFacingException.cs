using System;
using System.Runtime.Serialization;

[Serializable]
internal class PlayerFacingException : Exception {
  public PlayerFacingException() {
  }

  public PlayerFacingException(string message) : base(message) {
  }

  public PlayerFacingException(string message, Exception innerException) : base(message, innerException) {
  }

  protected PlayerFacingException(SerializationInfo info, StreamingContext context) : base(info, context) {
  }
}
