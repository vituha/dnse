namespace VS.Library.Collections.Joins
{
    /// <summary>
    /// Represents a pair of matching elements from two sequences being joined.
    /// </summary>
    /// <remarks>A side with no match holds the default value of its type. Use nullable or reference types to tell that apart from a real value.</remarks>
    /// <typeparam name="TOuter">Type of outer sequence elements.</typeparam>
    /// <typeparam name="TInner">Type of inner sequence elements.</typeparam>
    public struct JoinMatch<TOuter, TInner>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="JoinMatch{TOuter, TInner}"/> struct.
        /// </summary>
        /// <param name="outer">Outer sequence element.</param>
        /// <param name="inner">Inner sequence element.</param>
        public JoinMatch(TOuter outer, TInner inner) : this()
        {
            Inner = inner;
            Outer = outer;
        }

        /// <summary>
        /// Element of outer sequence.
        /// </summary>
        /// <value>
        /// Element instance.
        /// </value>
        public TOuter Outer { get; private set; }

        /// <summary>
        /// Element of inner sequence.
        /// </summary>
        /// <value>
        /// Element instance.
        /// </value>
        public TInner Inner { get; private set; }
    }
}