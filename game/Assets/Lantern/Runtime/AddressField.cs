using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lantern
{
    /// <summary>
    /// A text box that keyboard and controller players can also leave. Unity's own claims every input while
    /// it has the focus, so Up and Down would never move on from it.
    /// </summary>
    internal sealed class AddressField : InputField
    {
        public override void OnUpdateSelected(BaseEventData eventData)
        {
            base.OnUpdateSelected(eventData);
            eventData.Reset();
        }
    }
}
