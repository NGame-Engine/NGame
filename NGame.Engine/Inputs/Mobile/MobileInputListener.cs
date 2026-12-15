namespace NGame.Inputs.Mobile;



public class MobileInputListener
{
	event Action<TappedEventArgs>? Tapped;
	event Action<SwipedEventArgs>? Swiped;
	event Action<PinchEventArgs>? Pinched;
	event Action<PanEventArgs>? Panned;


	public void RaiseTapped(TappedEventArgs eventArgs) =>
		Tapped?.Invoke(eventArgs);


	public void RaiseSwiped(SwipedEventArgs eventArgs) =>
		Swiped?.Invoke(eventArgs);


	public void RaisePinched(PinchEventArgs eventArgs) =>
		Pinched?.Invoke(eventArgs);


	public void RaisePanned(PanEventArgs eventArgs) =>
		Panned?.Invoke(eventArgs);
}
