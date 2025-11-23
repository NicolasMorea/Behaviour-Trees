#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace BehaviourTreeNS {
    // permet d avoir une frontiere amovible entre deux fenetres
    public class SplitView : TwoPaneSplitView {
        [System.Obsolete]
        public new class UxmlFactory : UxmlFactory<SplitView, TwoPaneSplitView.UxmlTraits> { }
    }
}
#endif