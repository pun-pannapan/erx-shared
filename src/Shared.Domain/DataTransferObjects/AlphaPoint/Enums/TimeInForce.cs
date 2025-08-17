namespace Shared.Domain.DataTransferObjects.AlphaPoint.Enums;

public enum TimeInForce
{
    /// <summary>
    /// Error condition
    /// </summary>
    Unknown,
    /// <summary>
    /// good 'til canceled, the default
    /// </summary>
    // ReSharper disable once InconsistentNaming
    GTC,
    /// <summary>
    /// execute as close to opening price as possible
    /// </summary>
    // ReSharper disable once InconsistentNaming
    OPG,
    /// <summary>
    /// immediate or canceled
    /// </summary>
    // ReSharper disable once InconsistentNaming
    IOC,
    /// <summary>
    /// fill-or-kill — fill immediately or kill immediately
    /// </summary>
    // ReSharper disable once InconsistentNaming
    FOK,
    /// <summary>
    /// good 'til executed
    /// </summary>
    // ReSharper disable once InconsistentNaming
    GTX,
    /// <summary>
    /// good 'til date
    /// </summary>
    // ReSharper disable once InconsistentNaming
    GTD
}
