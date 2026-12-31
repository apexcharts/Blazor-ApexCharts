using ApexCharts.Internal;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Options;
using Microsoft.JSInterop;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;


namespace ApexCharts;


///  <inheritdoc/>
public class ApexChartService : IApexChartService
{

    /// <summary>
    /// Initialize a new instance of the <see cref="ApexChartService"/> class
    /// </summary>
    /// <param name="jSRuntime"></param>
    /// <param name="httpClientFacory"></param>
    /// <param name="navManager"></param>
    /// <param name="serviceOptions"></param>
    public ApexChartService(IJSRuntime jSRuntime, IHttpClientFactory httpClientFacory, NavigationManager navManager, ApexChartsServiceOptions serviceOptions)
    {
        this.jSRuntime = jSRuntime;
        this.httpClient = httpClientFacory.CreateClient();
       
        httpClient.BaseAddress = new Uri(navManager.BaseUri + "_content/Blazor-ApexCharts/");
        PopulateBuiltInLocales();
        // ApexChartsServiceOptions is a singleton shared by every scope (every Blazor Server circuit).
        // Work on a copy so that changing the global options here never reaches other users.
        globalOptions = OptionsCopier.DeepCopy(serviceOptions.GlobalOptions);

        if (globalOptions != null)
        {
            globalOptionsInitialized = false;
        }
        else
        {
            globalOptions ??= new ApexChartBaseOptions();
        }

        igniteUIInitialized = !serviceOptions.IgniteUI;

        licenseKey = serviceOptions.LicenseKey;
        if (!string.IsNullOrWhiteSpace(licenseKey))
        {
            licenseInitialized = false;
        }
    }

    private readonly ConcurrentDictionary<string, IApexChartBase> charts = new();
    private readonly Dictionary<string, LocaleResource> locales = new();
    private readonly IJSRuntime jSRuntime;
    private IApexChartBaseOptions globalOptions;
    private HttpClient httpClient;
    private readonly string licenseKey;

    private bool globalOptionsInitialized = true;
    private bool licenseInitialized = true;
    private bool igniteUIInitialized = true;


    ///  <inheritdoc/>
    public List<IApexChartBase> Charts => charts.Values.ToList();

    ///  <inheritdoc/>
    public List<LocaleResource> LocaleResources => locales.Values.ToList();

    ///  <inheritdoc/>
    public IApexChartBaseOptions GlobalOptions => globalOptions;

    private void PopulateBuiltInLocales()
    {
        locales.Clear();
        locales.Add("ar", new LocaleResource { Name = "ar", Language = "Arabic" });
        locales.Add("az", new LocaleResource { Name = "az", Language = "Azerbaijani" });
        locales.Add("be-cyrl", new LocaleResource { Name = "be-cyrl", Language = "Belarusian (Cyrillic)" });
        locales.Add("be-latn", new LocaleResource { Name = "be-latn", Language = "Belarusian (Latin)" });
        locales.Add("bn", new LocaleResource { Name = "bn", Language = "Bengali" });
        locales.Add("ca", new LocaleResource { Name = "ca", Language = "Catalan" });
        locales.Add("cs", new LocaleResource { Name = "cs", Language = "Czech" });
        locales.Add("da", new LocaleResource { Name = "da", Language = "Danish" });
        locales.Add("de", new LocaleResource { Name = "de", Language = "German" });
        locales.Add("el", new LocaleResource { Name = "el", Language = "Greek" });
        locales.Add("en", new LocaleResource { Name = "en", Language = "English" });
        locales.Add("es", new LocaleResource { Name = "es", Language = "Spanish" });
        locales.Add("et", new LocaleResource { Name = "et", Language = "Estonian" });
        locales.Add("eu", new LocaleResource { Name = "eu", Language = "Basque" });
        locales.Add("fa", new LocaleResource { Name = "fa", Language = "Persian" });
        locales.Add("fi", new LocaleResource { Name = "fi", Language = "Finnish" });
        locales.Add("fr", new LocaleResource { Name = "fr", Language = "French" });
        locales.Add("he", new LocaleResource { Name = "he", Language = "Hebrew" });
        locales.Add("hi", new LocaleResource { Name = "hi", Language = "Hindi" });
        locales.Add("hr", new LocaleResource { Name = "hr", Language = "Croatian" });
        locales.Add("hu", new LocaleResource { Name = "hu", Language = "Hungarian" });
        locales.Add("hy", new LocaleResource { Name = "hy", Language = "Armenian" });
        locales.Add("id", new LocaleResource { Name = "id", Language = "Indonesian" });
        locales.Add("it", new LocaleResource { Name = "it", Language = "Italian" });
        locales.Add("ja", new LocaleResource { Name = "ja", Language = "Japanese" });
        locales.Add("ka", new LocaleResource { Name = "ka", Language = "Georgian" });
        locales.Add("ko", new LocaleResource { Name = "ko", Language = "Korean" });
        locales.Add("lt", new LocaleResource { Name = "lt", Language = "Lithuanian" });
        locales.Add("lv", new LocaleResource { Name = "lv", Language = "Latvian" });
        locales.Add("ms", new LocaleResource { Name = "ms", Language = "Malay" });
        locales.Add("nb", new LocaleResource { Name = "nb", Language = "Norwegian Bokmål" });
        locales.Add("nl", new LocaleResource { Name = "nl", Language = "Dutch" });
        locales.Add("pl", new LocaleResource { Name = "pl", Language = "Polish" });
        locales.Add("pt-br", new LocaleResource { Name = "pt-br", Language = "Portuguese (Brazil)" });
        locales.Add("pt", new LocaleResource { Name = "pt", Language = "Portuguese" });
        locales.Add("sr", new LocaleResource { Name = "sr", Language = "Serbian" });
        locales.Add("ru", new LocaleResource { Name = "ru", Language = "Russian" });
        locales.Add("sv", new LocaleResource { Name = "sv", Language = "Swedish" });
        locales.Add("sk", new LocaleResource { Name = "sk", Language = "Slovak" });
        locales.Add("sl", new LocaleResource { Name = "sl", Language = "Slovenian" });
        locales.Add("sq", new LocaleResource { Name = "sq", Language = "Albanian" });
        locales.Add("tg", new LocaleResource { Name = "tg", Language = "Tajik" });
        locales.Add("th", new LocaleResource { Name = "th", Language = "Thai" });
        locales.Add("tr", new LocaleResource { Name = "tr", Language = "Turkish" });
        locales.Add("uk", new LocaleResource { Name = "uk", Language = "Ukrainian" });
        locales.Add("vi", new LocaleResource { Name = "vi", Language = "Vietnamese" });
        locales.Add("zh-cn", new LocaleResource { Name = "zh-cn", Language = "Chinese (China)" });
        locales.Add("zh-tw", new LocaleResource { Name = "zh-tw", Language = "Chinese (Taiwan)" });
    }

    ///  <inheritdoc/>
    public async Task SetLocaleAsync(LocaleResource localeResource, bool reRenderCharts)
    {
        localeResource.Locale ??= await httpClient.GetFromJsonAsync<ChartLocale>(localeResource.GetFileName(), ChartSerializer.GetOptions());
        await SetLocaleAsync(localeResource.Locale, reRenderCharts);
    }

    ///  <inheritdoc/>
    public async Task SetLocaleAsync(ChartLocale locale, bool reRenderCharts)
    {
        globalOptions.Chart ??= new();
        globalOptions.Chart.DefaultLocale = locale.Name;
        globalOptions.Chart.Locales = new List<ChartLocale> { locale };
        await SetGlobalOptionsAsync(globalOptions, reRenderCharts);
    }

   


    ///  <inheritdoc/>
    public async Task InitalizeChartAsync(string javascriptPath = null)
    {
        await JSLoader.LoadAsync(jSRuntime, javascriptPath);
        await InitializeLicenseAsync();
        await InitializeIgniteUIAsync();
        await GlobalOptionsInitializedAsync();
    }

    ///  <inheritdoc/>
    public async Task ReRenderChartsAsync()
    {
        await Task.WhenAll(Charts.ToList().Select(e => e.RenderAsync()));
    }


    ///  <inheritdoc/>
    public async Task SetGlobalOptionsAsync(bool reRenderCharts)
    {
        var jSObjectReference = await JSLoader.LoadAsync(jSRuntime, globalOptions?.Blazor?.JavascriptPath);
        var json = ChartSerializer.SerializeOptions(globalOptions);
        await jSObjectReference.InvokeVoidAsync("blazor_apexchart.setGlobalOptions", json);

        globalOptionsInitialized = true;

        if (reRenderCharts)
        {
            await ReRenderChartsAsync();
        }
    }

    ///  <inheritdoc/>
    public async Task SetGlobalOptionsAsync(IApexChartBaseOptions options, bool reRenderCharts)
    {
        options ??= new ApexChartBaseOptions();
        globalOptions = options;
        await SetGlobalOptionsAsync(reRenderCharts);
    }

    ///  <inheritdoc/>
    public async Task SetLicenseAsync(string licenseKey)
    {
        if (string.IsNullOrWhiteSpace(licenseKey)) { return; }
        var jSObjectReference = await JSLoader.LoadAsync(jSRuntime, globalOptions?.Blazor?.JavascriptPath);
        await jSObjectReference.InvokeVoidAsync("blazor_apexchart.setLicense", licenseKey);
    }

    ///  <inheritdoc/>
    public async Task RegisterCrossfilterAsync(string id, object records)
    {
        if (string.IsNullOrWhiteSpace(id)) { return; }
        var jSObjectReference = await JSLoader.LoadAsync(jSRuntime, globalOptions?.Blazor?.JavascriptPath);
        await jSObjectReference.InvokeVoidAsync("blazor_apexchart.registerCrossfilter", id, records);
    }

    ///  <inheritdoc/>
    public async Task ResetCrossfilterAsync(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) { return; }
        var jSObjectReference = await JSLoader.LoadAsync(jSRuntime, globalOptions?.Blazor?.JavascriptPath);
        await jSObjectReference.InvokeVoidAsync("blazor_apexchart.resetCrossfilter", id);
    }

    ///  <inheritdoc/>
    public async Task SubscribeCrossfilterAsync<T>(string id, DotNetObjectReference<T> handler) where T : class
    {
        if (string.IsNullOrWhiteSpace(id) || handler == null) { return; }
        var jSObjectReference = await JSLoader.LoadAsync(jSRuntime, globalOptions?.Blazor?.JavascriptPath);
        await jSObjectReference.InvokeVoidAsync("blazor_apexchart.onCrossfilterChange", id, handler);
    }

    private readonly SemaphoreSlim _igniteUISemaphore = new(1, 1);
    ///  <inheritdoc/>
    public async Task InitializeIgniteUIAsync()
    {
        if (igniteUIInitialized) { return; }

        await _igniteUISemaphore.WaitAsync();
        try
        {
            if (!igniteUIInitialized)
            {
                var jSObjectReference = await JSLoader.LoadAsync(jSRuntime, globalOptions?.Blazor?.JavascriptPath);
                await jSObjectReference.InvokeAsync<bool>("blazor_apexchart.loadIgniteUI");
                igniteUIInitialized = true;
            }
        }
        catch (JSException ex)
        {
            // A missing add-on, or a custom JavascriptPath script without the loader, never blocks a chart.
            igniteUIInitialized = true;
            Console.WriteLine($"Blazor-ApexCharts: the Ignite UI add-on was not loaded: {ex.Message}");
        }
        finally
        {
            _igniteUISemaphore.Release();
        }
    }

    private readonly SemaphoreSlim _licenseSemaphore = new(1, 1);
    ///  <inheritdoc/>
    public async Task InitializeLicenseAsync()
    {
        if (licenseInitialized) { return; }

        await _licenseSemaphore.WaitAsync();
        try
        {
            if (!licenseInitialized)
            {
                await SetLicenseAsync(licenseKey);
                licenseInitialized = true;
            }
        }
        finally
        {
            _licenseSemaphore.Release();
        }
    }

    private readonly SemaphoreSlim _semaphore = new(1, 1);
    ///  <inheritdoc/>
    public async Task GlobalOptionsInitializedAsync()
    {
        if (globalOptionsInitialized) { return; }

        await _semaphore.WaitAsync();
        try
        {
            await CheckGlobalOptionsInitializedAsync();
        }
        catch (Exception)
        {
            throw;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private async Task CheckGlobalOptionsInitializedAsync()
    {
        if (!globalOptionsInitialized)
        {
            await SetGlobalOptionsAsync(globalOptions, false);
        }
    }

    /// <summary>
    /// Used to register an chart, Internal usage
    /// </summary>
    /// <param name="apexChart"></param>
    public void RegisterChart(IApexChartBase apexChart)
    {
        charts.TryAdd(apexChart.ChartId, apexChart);
    }

    /// <summary>
    /// Used to UnRegister an chart, Internal usage
    /// </summary>
    /// <param name="apexChart"></param>
    public void UnRegisterChart(IApexChartBase apexChart)
    {
        // Remove the entry only if it belongs to this chart, never another chart that uses the same id.
        charts.TryRemove(new KeyValuePair<string, IApexChartBase>(apexChart.ChartId, apexChart));
    }


}
