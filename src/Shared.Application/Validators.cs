using FluentValidation;
using Shared.Application.Interfaces;
using System.Globalization;

namespace Shared.Application;

public static class Validators
{
    public static IRuleBuilderOptions<T, string> ApexAccountMustExist<T>(
        this IRuleBuilder<T, string> ruleBuilder,
        IMySqlRepository mySqlRepository)
    {
        return ruleBuilder.MustAsync(async (email, cancellationToken) =>
            {
                var user = await mySqlRepository.GetUserByEmailAsync(email);
                return user is not null;
            })
            .WithMessage("Account not found");
    }

    public static IRuleBuilderOptions<T, string> AssetMustExist<T>(
        this IRuleBuilder<T, string> ruleBuilder,
        IMySqlRepository mySqlRepository)
    {
        return ruleBuilder.MustAsync(async (symbol, cancellationToken) =>
            {
                var product = await mySqlRepository.GetProductBySymbolAsync(symbol);
                return product is not null;
            })
            .WithMessage("{PropertyName} {PropertyValue} not found");
    }

    public static IRuleBuilderOptions<T, string> ValidDateTime<T>(
        this IRuleBuilder<T, string> ruleBuilder,
        IDateTimeProvider provider)
    {
        return ruleBuilder.Must(e => provider.TryParse(e, out _))
            .WithMessage("{PropertyName} {PropertyValue} invalid datetime format");
    }

    public static IRuleBuilderOptions<T, string> MustValidEnum<T>(this IRuleBuilder<T, string> ruleBuilder, Type enumType)
    {
        return ruleBuilder
            .Must(e => Enum.TryParse(enumType, e, true, out _))
            .WithMessage(e => $"Invalid {{PropertyName}}, available values are [{string.Join(",", Enum.GetNames(enumType))}]");
    }

    public static IRuleBuilderOptions<T, string> MustValidDateTimeFormat<T>(this IRuleBuilder<T, string> ruleBuilder, params string[] formats)
    {
        return ruleBuilder
            .Must(e => DateTime.TryParseExact(e, formats, null, DateTimeStyles.AssumeUniversal, out _))
            .WithMessage(e => $"{{PropertyName}} invalid datetime format, use \"{string.Join(" or ", formats)}\" format");
    }

    public static IRuleBuilderOptions<T, string> MustValidDateTimeLessOrEqual<T>(this IRuleBuilder<T, string> ruleBuilder, IDateTimeProvider dateTimeProvider, DateTime dateTime)
    {
        return ruleBuilder
            .Must(e =>
            {
                var dt = dateTimeProvider.Parse(e);
                return dt <= dateTime;
            })
            .WithMessage(e => $"{{PropertyName}} must be less or equal \"{dateTime:yyyy-MM-dd}\"");
    }

    public static IRuleBuilderOptions<T, int> ProductMustExists<T>(this IRuleBuilder<T, int> ruleBuilder, IMySqlRepository mySqlRepository)
    {
        return ruleBuilder
            .MustAsync(async (q, c, t) =>
            {
                var product = await mySqlRepository.GetProductByIdAsync(c);
                return product is not null;
            })
            .WithMessage("Product not found");
    }

    public static IRuleBuilderOptions<T, int> InstrumentMustExists<T>(this IRuleBuilder<T, int> ruleBuilder, IMySqlRepository mySqlRepository)
    {
        return ruleBuilder
            .MustAsync(async (q, c, t) =>
            {
                var instrument = await mySqlRepository.GetInstrumentByIdAsync(c);
                return instrument is not null;
            })
            .WithMessage("Instrument not found");
    }

    public static IRuleBuilderOptions<T, string> MustValidThaiIdCardNumber<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .Must(e =>
            {
                var x = e
                    .Where(f => int.TryParse(f.ToString(), out _))
                    .Select(f => int.Parse(f.ToString()))
                    .ToList();

                if (x.Count != 13) return false;
                var sum = 0;
                for (var i = 0; i < x.Count - 1; i++)
                {
                    sum += x[i] * (13 - i);
                }
                var mod = sum % 11;
                var remainder = int.Parse((11 - mod).ToString()[^1..]);
                return remainder == x.LastOrDefault();
            })
            .WithMessage("{PropertyName} '{PropertyValue}' invalid");
    }

    public static IRuleBuilderOptions<T, string> FileExtension<T>(this IRuleBuilder<T, string> ruleBuilder, params string[] extensions)
    {
        return ruleBuilder
            .Must(e => extensions.Any(e.EndsWith))
            .WithMessage("Invalid file extension");
    }

    public static IRuleBuilderOptions<T, byte[]> FileContent<T>(this IRuleBuilder<T, byte[]> ruleBuilder)
    {
        return ruleBuilder
            .Must(e => e.Length > 0)
            .WithMessage("File content not found");
    }
}
