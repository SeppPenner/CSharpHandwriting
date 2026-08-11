// --------------------------------------------------------------------------------------------------------------------
// <copyright file="NeuronalNetworkWeight.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   The neuronal network weight class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace NeuronalNetworkLibrary.NeuronalNetworkWeights;

/// <inheritdoc cref="IArchiveSerialization"/>
/// <summary>
/// The neuronal network weight class.
/// </summary>
/// <seealso cref="IArchiveSerialization"/>
public sealed class NeuronalNetworkWeight : IArchiveSerialization
{
    /// <summary>
    /// The value. This is a field and not only a property because the back propagation updates it with
    /// <see cref="Interlocked.CompareExchange(ref double, double, double)"/>, which needs a reference.
    /// </summary>
    private double value;

    /// <summary>
    /// Initializes a new instance of the <see cref="NeuronalNetworkWeight"/> class.
    /// </summary>
    public NeuronalNetworkWeight()
    {
        this.Label = string.Empty;
        this.Value = 0.0;
        this.DiagonalHessian = 0.0;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="NeuronalNetworkWeight"/> class.
    /// </summary>
    /// <param name="label">The label.</param>
    /// <param name="value">The value.</param>
    public NeuronalNetworkWeight(string label, double value = 0.0)
    {
        this.Label = label;
        this.Value = value;
        this.DiagonalHessian = 0.0;
    }

    /// <summary>
    /// Gets the label.
    /// </summary>
    public string Label { get; }

    /// <summary>
    /// Gets or sets the diagonal Hessian.
    /// </summary>
    public double DiagonalHessian { get; set; }

    /// <summary>
    /// Gets or sets the value.
    /// </summary>
    public double Value
    {
        get => this.value;
        set => this.value = value;
    }

    /// <inheritdoc cref="IArchiveSerialization"/>
    /// <summary>
    /// Serializes the archive.
    /// </summary>
    /// <param name="archive">The archive.</param>
    /// <seealso cref="IArchiveSerialization"/>
    public void Serialize(Archive archive)
    {
    }

    /// <summary>
    /// Sets <see cref="Value"/> to <paramref name="newValue"/> if it currently is <paramref name="comparand"/>.
    /// The back propagation threads share the weights, so the update needs to be atomic.
    /// </summary>
    /// <param name="newValue">The new value.</param>
    /// <param name="comparand">The value that is expected to be the current one.</param>
    /// <returns>The value before the call, which is <paramref name="comparand"/> if the value was written.</returns>
    public double CompareExchangeValue(double newValue, double comparand)
    {
        return Interlocked.CompareExchange(ref this.value, newValue, comparand);
    }
}
