using Common.DTOs.Warranty;
using TenantConfigurationManagement.Services;
using Microsoft.Extensions.Logging;
using Common.Models.Configs.CustomerSystems;
using Common.Models.Configs;
using Common.Utilities;
using static Common.DTOs.Warranty.CreateWarrantyDTO;
using static Common.DTOs.ERP.WarehouseDTOs;
using Common.Models;
using Common.DTOs.ERP.Warranty;
using Common.DTOs.ERP.RMA;
using Common.DTOs.ERP.RMA.RMA_Requests;
using Eclipse;
using Common.DTOs.ERP;
using TenantConfigurationManagement.Interfaces;
using TenantConfigurationManagement.Abstracts;

namespace Integrations.CustomerSystems
{
    public class EclipseFactory : ICustomerSystemFactory
    {
        private readonly ILogger<Eclipse> _logger;
        private readonly SystemConfigService<Eclipse_Config> _eclipseConfigService;
        private readonly ICacheService _cacheService;
        private readonly IHttpClientFactory _httpClientFactory;

        public EclipseFactory(
            ILogger<Eclipse> logger,
            SystemConfigService<Eclipse_Config> eclipseConfigService,
            ICacheService cacheService,
            IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _eclipseConfigService = eclipseConfigService;
            _cacheService = cacheService;
            _httpClientFactory = httpClientFactory;
        }

        public CustomerSystem CreateSystem()
        {
            return new Eclipse(_logger, _eclipseConfigService, _cacheService, _httpClientFactory);
        }
    }
    public class Eclipse : CustomerSystem, IERP_CustomerHub
    {
        private readonly ILogger<Eclipse> _logger;
        private ILogger<Eclipse> _tenantLogger;
        private readonly SystemConfigService<Eclipse_Config> _eclipseConfigService;
        private readonly ICacheService _cacheService;
        private readonly IHttpClientFactory _httpClientFactory;
        private EclipseAPI _eclipseAPI;
        private Eclipse_Config _eclipseConfig;
        private string? _currentTenantId;
        private Guid? _currentSystemId;
        private readonly SemaphoreSlim _initLock = new SemaphoreSlim(1, 1);

        public Eclipse(
            ILogger<Eclipse> logger, 
            SystemConfigService<Eclipse_Config> eclipseConfigService, 
            ICacheService cacheService,
            IHttpClientFactory httpClientFactory)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _eclipseConfigService = eclipseConfigService ?? throw new ArgumentNullException(nameof(eclipseConfigService));
            _cacheService = cacheService ?? throw new ArgumentNullException(nameof(cacheService));
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
            _logger.LogInformation("Created new Eclipse instance");
        }

        #region Overrides
        public override async Task Initialize(string tenantId, Guid? id = null)
        {
            await _initLock.WaitAsync();
            try
            {
                // Only reinitialize if tenant or system ID has changed
                if (tenantId != _currentTenantId || id != _currentSystemId)
                {
                    _tenantLogger = new TenantLogger<Eclipse>(_logger, tenantId);
                    _tenantLogger.LogInformation($"Initializing Eclipse for tenant {tenantId} and system ID {id}");

                    var config = await GetConfig(tenantId, id);
                    if (config == null)
                    {
                        _tenantLogger.LogWarning($"No Eclipse configuration found for tenant {tenantId}");
                        _eclipseConfig = null;
                        _eclipseAPI = null;
                        return;
                    }

                    _eclipseConfig = config;
                    _currentTenantId = tenantId;
                    _eclipseAPI = new EclipseAPI(_currentTenantId, _eclipseConfig, _httpClientFactory);
                    _currentSystemId = id;

                    _tenantLogger.LogInformation($"Successfully initialized Eclipse for tenant {tenantId}");
                }
            }
            finally
            {
                _initLock.Release();
            }
        }

        public override bool IsConfigured()
        {
            return _eclipseConfig != null;
        }
        
        public override string GetSystemName()
        {
            return "Eclipse";
        }

        public override Guid? GetSystemId()
        {
            return _eclipseConfig?.id;
        }

        public override ASystemConfig GetConfig()
        {
            return _eclipseConfig;
        }

        public override Dictionary<string, object> GetCustomFields()
        {
            return [];
        }

        public override bool IsTypeEnabled(CustomerSystemType type)
        {
            bool enabled = false;
            switch(type)
            {
                case CustomerSystemType.erp:
                    enabled = _eclipseConfig != null ? _eclipseConfig.erp_enabled : false;
                    break;
            }
            return enabled;
        }
        public override bool IsType(CustomerSystemType type)
        {
            return type == CustomerSystemType.erp;
        }
        public async Task<Eclipse_Config?> GetConfig(string tenantId, Guid? id = null)
        {
            Eclipse_Config? config = null;
            if (id != null)
            {
                config = await _eclipseConfigService.GetByIdAsync(id.Value);
            }
            else
            {
                config = await _eclipseConfigService.GetByTenantAsync(tenantId);
            }
            return config;
        }
        private async Task CleanupAsync()
        {
            if (_eclipseAPI != null)
            {
                _eclipseAPI.Dispose();
                _eclipseAPI = null;
            }
            _eclipseConfig = null;
            _currentTenantId = null;
            _currentSystemId = null;
        }
        protected override void Dispose(bool disposing)
        {
            if (!IsDisposed)
            {
                if (disposing)
                {
                    _initLock.Dispose();
                    _eclipseConfig = null;
                    _currentTenantId = null;
                    _currentSystemId = null;
                    if (_eclipseAPI != null)
                    {
                        _eclipseAPI.Dispose();
                        _eclipseAPI = null;
                    }
                }
                base.Dispose(disposing);
            }
        }

        ~Eclipse()
        {
            Dispose(false);
        }
        #endregion

        #region Warranty Operations
        public async Task<OrderDetailsDTO.OrderStatus> Get_Erp_Orders_Status_v1(string orderNumber)
        {
            try
            {
                throw new NotImplementedException();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<DefaultWarehouse.Response> Get_Erp_Defaultwarehouse_v1(string customerId)
        {
            try
            {
                throw new NotImplementedException();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Warehouse>> Get_Erp_Allwarehouses_v1()
        {
            try
            {
                throw new NotImplementedException();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<Warehouse>> Get_Erp_Productinventory_v1(string productCode)
        {
            try
            {
                throw new NotImplementedException();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ProductDTOs.Pricing.Response> Get_Erp_Productprice_v1(List<ParameterFilter> parameters)
        {
            try
            {
                throw new NotImplementedException();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Warehouse> Get_Erp_Warehouseinformation_v1(string warehouseId)
        {
            try
            {
                throw new NotImplementedException();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<erp_serialnumber_dto>> Get_Erp_Orders_Serialnumbers_v1(List<ParameterFilter> parameters)
        {
            try
            {
                throw new NotImplementedException();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<CreateWarrantyDTO.ReplacementResponse> Post_Erp_Warranty_Replacementorder_v1(Request_ReplacementOrder request)
        {
            try
            {
                throw new NotImplementedException();
            }
            catch(Exception)
            {
                throw;
            }
        }

        public async Task<ReturnMerchandiseResponse> Post_Erp_Warranty_Returnmerchandise_v1(CreateWarrantyDTO.Request_Credit request)
        {
            try
            {
                throw new NotImplementedException();
            }
            catch(Exception)
            {
                throw;
            }
        }


        public async Task<CustomerDTO.Contact> Post_Erp_Contact_Create_v1(GetOrCreateContactDTO.Request newCustomer)
        {
            try
            {
                throw new NotImplementedException();
            }
            catch(Exception)
            {
                throw;
            }
        }
        #endregion

        #region Code Operations
        public async Task<List<erp_code_dto>> Get_Erp_Code_Adjustment_Reasons_v1()
        {
            try
            {
                string cacheKey = $"tenant:{_eclipseConfig?.tenantid}:erp:adjustment_codes:list:v1";
                return await _cacheService.GetFromCacheOrRefresh(
                    cacheKey,
                    async () => await _eclipseAPI.GetAllAdjustmentReasons()
                );
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<erp_code_dto>> Get_Erp_Code_Rma_Reasons_v1()
        {
            try
            {
                string cacheKey = $"tenant:{_eclipseConfig?.tenantid}:erp:reason_codes:list:v1";
                return await _cacheService.GetFromCacheOrRefresh(
                    cacheKey,
                    async () => await _eclipseAPI.GetAllReasonCodes()
                );
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<erp_code_dto>> Get_Erp_Code_Other_v1()
        {
            try
            {
                throw new NotImplementedException();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Customer Operations
        public async Task<List<CustomerDTO>> Get_Erp_Customers_v1()
        {
            try
            {
                string cacheKey = $"tenant:{_eclipseConfig?.tenantid}:erp:customers:list:v1";
                var customerList = await _cacheService.GetFromCacheOrRefresh(
                    cacheKey,
                    async () => await _eclipseAPI.GetAllCustomers()
                );

                return customerList.Select(customer => new CustomerDTO
                {
                    CompanyId = customer.CompanyId,
                    CompanyName = customer.CompanyName
                }).ToList();

            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<erp_company_dto>> Get_Erp_Customers_v2()
        {
            try
            {
                string cacheKey = $"tenant:{_eclipseConfig?.tenantid}:erp:customers:list:v2";
                return await _cacheService.GetFromCacheOrRefresh(
                    cacheKey,
                    async () => await _eclipseAPI.GetAllCustomers()
                );
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<erp_company_dto>> Get_Erp_Customers_v1(List<ParameterFilter> parameters)
        {
            try
            {
                throw new NotImplementedException();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<erp_company_dto> Get_Erp_Customer_v1(string customerId)
        {
            try
            {
                return await _eclipseAPI.GetCustomerWithId(customerId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<erp_contact_dto>> Get_Erp_Customer_Contacts_v1(List<ParameterFilter> parameters)
        {
            try
            {
                var customerId = parameters?.FirstOrDefault(p =>
                    p.PropertyName.Equals("customerId", StringComparison.OrdinalIgnoreCase));

                if(string.IsNullOrEmpty(customerId?.Value))
                {
                    throw new ArgumentException("Required parameter 'customerId' is required");
                }
                return await _eclipseAPI.GetAllCustomerContacts(customerId.Value);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_contact_dto> Get_Erp_Customer_Contact_v1(List<ParameterFilter> parameters)
        {
            try
            {
                var customerId = parameters?.FirstOrDefault(p =>
                    p.PropertyName.Equals("customerId", StringComparison.OrdinalIgnoreCase));
                var contactId = parameters?.FirstOrDefault(p =>
                    p.PropertyName.Equals("contactId", StringComparison.OrdinalIgnoreCase));

                if (string.IsNullOrEmpty(customerId?.Value))
                {
                    throw new ArgumentException("Required parameter 'customerId' is required");
                }

                if (string.IsNullOrEmpty(contactId?.Value))
                {
                    throw new ArgumentException("Required parameter 'contactId' is required");
                }

                return await _eclipseAPI.GetCompanyContactWithId(customerId.Value, contactId.Value);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<erp_contact_dto>> Get_Erp_Customers_Contacts_v1(List<ParameterFilter> parameters)
        {
            try
            {
                throw new NotImplementedException();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Task<erp_contact_dto> Post_Erp_Customer_Contact_v1(erp_contact_dto request)
        {
            try
            {
                throw new NotImplementedException();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Corporation Operations
        public async Task<List<erp_company_dto>> Get_Erp_Corporations_v1()
        {
            try
            {
                throw new NotImplementedException();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_company_dto> Get_Erp_Corporation_v1(string corporationId)
        {
            try
            {
                throw new NotImplementedException();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<erp_contact_dto>> Get_Erp_Corporation_Contacts_v1(List<ParameterFilter> parameters)
        {
            try
            {
                throw new NotImplementedException();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_contact_dto> Get_Erp_Corporation_Contract_v1(List<ParameterFilter> parameters)
        {
            try
            {
                throw new NotImplementedException();
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        public async Task<List<erp_contact_dto>> Get_Erp_Corporations_Contacts_v1(List<ParameterFilter> parameters)
        {
            /// <param name="parameters">Query parameters: customerId, firstName, lastName, emailAddress</param>
            try
            {
                throw new NotImplementedException();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Vendor Operations
        public async Task<List<erp_company_dto>> Get_Erp_Vendors_v1()
        {
            try
            {
                string cacheKey = $"tenant:{_eclipseConfig?.tenantid}:erp:vendors:list:v1";
                return await _cacheService.GetFromCacheOrRefresh(
                    cacheKey,
                    async () => await _eclipseAPI.GetAllVendors());
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_company_dto> Get_Erp_Vendor_v1(string vendorId)
        {
            try
            {
                return await _eclipseAPI.GetVendorWithId(vendorId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<erp_contact_dto>> Get_Erp_Vendor_Contacts_v1(string vendorId)
        {
            try
            {
                return await _eclipseAPI.GetAllVendorContacts(vendorId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_contact_dto> Get_Erp_Vendor_Contact_v1(List<ParameterFilter> parameters)
        {
            try
            {
                var vendorId = parameters?.FirstOrDefault(p =>
                    p.PropertyName.Equals("vendorId", StringComparison.OrdinalIgnoreCase));
                var contactId = parameters?.FirstOrDefault(p =>
                    p.PropertyName.Equals("contactId", StringComparison.OrdinalIgnoreCase));

                if (string.IsNullOrEmpty(vendorId?.Value))
                {
                    throw new ArgumentException("Required parameter 'vendorId' is required");
                }

                if (string.IsNullOrEmpty(contactId?.Value))
                {
                    throw new ArgumentException("Required parameter 'contactId' is required");
                }

                return await _eclipseAPI.GetVendorContactWithId(vendorId.Value, contactId.Value);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Salesrep Operations
        public async Task<List<erp_salesrep_dto>> Get_Erp_Salesreps_v1()
        {
            try
            {
                string cacheKey = $"tenant:{_eclipseConfig?.tenantid}:erp:salesReps:list:v1";
                return await _cacheService.GetFromCacheOrRefresh(
                    cacheKey,
                    async () => await _eclipseAPI.GetAllSalesRep()
                );
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_salesrep_dto?> Get_Erp_Salesrep_v1(string salesRepId)
        {
            try
            {
                return await _eclipseAPI.GetSalesRepById(salesRepId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Invoice Operations
        public async Task<List<erp_invoice_dto>> Get_Erp_Invoices_v1(List<ParameterFilter> parameters)
        {
            try
            {
                return await _eclipseAPI.GetInvoices(parameters);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<erp_invoice_dto>> Get_Erp_Invoices_v1()
        {
            try
            {
                string cacheKey = $"tenant:{_eclipseConfig?.tenantid}:erp:invoices:list:v1";
                return await _cacheService.GetFromCacheOrRefresh(
                    cacheKey,
                    async () => await _eclipseAPI.GetAllInvoices()
                );
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<erp_invoice_dto> Get_Erp_Invoice_v1(string invoiceNumber)
        {
            try
            {
                return await _eclipseAPI.GetInvoiceByInvoiceNumber(invoiceNumber);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Location Operations
        public async Task<List<erp_location_dto>> Get_Erp_Locations_v1()
        {
            try
            {
                string cacheKey = $"tenant:{_eclipseConfig?.tenantid}:erp:locations:list:v1";
                return await _cacheService.GetFromCacheOrRefresh(
                    cacheKey,
                    async () => await _eclipseAPI.GetAllLocations()
                );
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<erp_location_dto> Get_Erp_Location_v1(string locationId)
        {
            try
            {
                return await _eclipseAPI.GetLocationWithId(locationId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<erp_bin_dto>> Get_Erp_Location_Bins_v1(List<ParameterFilter> parameters)
        {
            /// <param name="parameters">Query parameters: locationId, itemId</param>
            try
            {
                // Extract locationId and itemId from parameters
                var locationId = parameters
                    .FirstOrDefault(p => p.PropertyName.Equals("locationId", StringComparison.OrdinalIgnoreCase))
                    ?.Value;

                var itemId = parameters
                    .FirstOrDefault(p => p.PropertyName.Equals("itemId", StringComparison.OrdinalIgnoreCase))
                    ?.Value;

                // Validate required parameters
                if (string.IsNullOrEmpty(locationId))
                {
                    throw new ArgumentException("locationId is required");
                }

                string cacheKey = $"tenant:{_eclipseConfig?.tenantid}:erp:bins:list:v1";
                return await _cacheService.GetFromCacheOrRefresh(
                    cacheKey,
                    async () => await _eclipseAPI.GetAllBinsWithLocationId(locationId)
                );
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<erp_bin_dto> Get_Erp_Location_Bin_v1(List<ParameterFilter> parameters)
        {
            /// <param name="parameters">Query parameters: locationId, binId</param>
            try
            {
                // Extract locationId and itemId from parameters
                var locationId = parameters
                    .FirstOrDefault(p => p.PropertyName.Equals("locationId", StringComparison.OrdinalIgnoreCase))
                    ?.Value;

                var binId = parameters
                    .FirstOrDefault(p => p.PropertyName.Equals("binId", StringComparison.OrdinalIgnoreCase))
                    ?.Value;

                // Validate required parameters
                if (string.IsNullOrEmpty(locationId))
                {
                    throw new ArgumentException("locationId is required");
                }

                if (string.IsNullOrEmpty(binId))
                {
                    throw new ArgumentException("binId is required");
                }

                // Call API with parameters
                return await _eclipseAPI.GetBinByLocationAndBinId(locationId, binId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Part Operations
        public async Task<List<erp_part_dto>> Get_Erp_Parts_v1()
        {
            try
            {
                string cacheKey = $"tenant:{_eclipseConfig?.tenantid}:erp:parts:list:v1";
                return await _cacheService.GetFromCacheOrRefresh(
                    cacheKey,
                    async () => await _eclipseAPI.GetAllParts()
                );
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<erp_part_dto>> Get_Erp_Parts_v1(List<ParameterFilter> parameters)
        {
            try
            {
                throw new NotImplementedException();

            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_part_dto> Get_Erp_Part_v1(string partId)
        {
            try
            {
                return await _eclipseAPI.GetPartById(partId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<erp_location_dto>> Get_Erp_Part_Stockable_Locations_v1(string locationId)
        {
            try
            {
                return await _eclipseAPI.GetAllLocationsByPartId(locationId);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<List<erp_part_availability_dto>> Get_Erp_Part_Availability_v1(List<ParameterFilter> parameters)
        {
            try
            {
                var partId = parameters
                    .FirstOrDefault(p => p.PropertyName.Equals("partId", StringComparison.OrdinalIgnoreCase))
                    ?.Value;
                
                // Validate required parameters
                if (string.IsNullOrEmpty(partId))
                {
                    throw new ArgumentException("partId is required");
                }
                return await _eclipseAPI.GetPartAvailability(partId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<erp_customer_part_price_dto> Get_Erp_Part_Customer_Price_v1(List<ParameterFilter> parameters)
        {
            try
            {
                // Extract partId from parameters
                var partId = parameters
                    .FirstOrDefault(p => p.PropertyName.Equals("partId", StringComparison.OrdinalIgnoreCase))
                    ?.Value;
                var customerId = parameters
                    .FirstOrDefault(p => p.PropertyName.Equals("customerId", StringComparison.OrdinalIgnoreCase))
                    ?.Value;

                // Validate required parameters
                if (string.IsNullOrEmpty(partId))
                {
                    throw new ArgumentException("partId is required");
                }
                if (string.IsNullOrEmpty(customerId))
                {
                    throw new ArgumentException("customerId is required");
                }
                return await _eclipseAPI.GetCustomerPartPrice(partId, customerId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Task<erp_vendor_part_price_dto> Get_Erp_Part_Vendor_Price_v1(List<ParameterFilter> parameters)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region RMA Operations
        // GET operations
        public async Task<erp_rma_dto> Get_Erp_Rma_v1(string rmaId)
        {
            try
            {
                return await _eclipseAPI.GetRmaByRmaNumber(rmaId);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // POST operations
        public async Task<erp_rma_dto> Post_Erp_Rma_v1(erp_rma_dto request)
        {
            try
            {
                return await _eclipseAPI.CreateRma(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        // PUT operations
        public async Task<erp_rma_dto> Put_Erp_Rma_Acknowledge_v1(erp_rma_acknowledge_dto request)
        {
            try
            {
                return await _eclipseAPI.AcknowledgeRma(request);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_rma_dto> Put_Erp_Rma_Add_Lines_v1(erp_rma_add_lines_dto request)
        {
            try
            {
                return await _eclipseAPI.RmaAddLines(request);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_rma_dto> Put_Erp_Rma_Cancel_v1(erp_rma_cancel_dto request)
        {
            try
            {
                return await _eclipseAPI.CancelRma(request);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_rma_dto> Put_Erp_Rma_Cancel_Lines_v1(erp_rma_cancel_lines_dto request)
        {
            try
            {
                return await _eclipseAPI.RmaCancelLines(request);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public Task<erp_rma_dto> Put_Erp_Rma_Class4id_v1(erp_rma_class4id_dto request)
        {
            try
            {
                throw new NotImplementedException();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_rma_dto> Put_Erp_Rma_Credit_v1(erp_rma_credit_lines_dto request)
        {
            try
            {
                return await _eclipseAPI.RmaCreditLines(request);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public Task<erp_rma_dto> Put_Erp_Rma_Documents_v1(erp_rma_document_link_dto request)
        {
            try
            {
                throw new NotImplementedException();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_rma_dto> Put_Erp_Rma_Header_Notes_v1(erp_rma_header_notes_dto request)
        {
            try
            {
                return await _eclipseAPI.RmaUpdateHeaderNotes(request);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_rma_dto> Put_Erp_Rma_Invoice_Link_v1(erp_rma_link_invoice_lines_dto request)
        {
            try
            {
                return await _eclipseAPI.RmaLinkInvoice(request);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_rma_dto> Put_Erp_Rma_Line_Notes_v1(erp_rma_line_notes_dto request)
        {
            try
            {
                return await _eclipseAPI.RmaUpdateLineNotes(request);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_rma_dto> Put_Erp_Rma_Price_v1(erp_rma_price_dto request)
        {
            try
            {
                return await _eclipseAPI.RmaUpdatePrice(request);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_rma_dto> Put_Erp_Rma_Problem_Description_v1(erp_rma_problem_description_dto request)
        {
            try
            {
                return await _eclipseAPI.RmaUpdateDescription(request);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_rma_dto> Put_Erp_Rma_Quantity_v1(erp_rma_quantity_dto request)
        {
            try
            {
                return await _eclipseAPI.RmaUpdateQuantity(request);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_rma_dto> Put_Erp_Rma_Reason_v1(erp_rma_reason_dto request)
        {
            try
            {
                return await _eclipseAPI.RmaUpdateReasonCode(request);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_rma_dto> Put_Erp_Rma_Items_v1(erp_rma_receive_lines_dto request)
        {
            try
            {
                return await _eclipseAPI.RmaRecieveLines(request);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_rma_dto> Put_Erp_Rma_Restocking_Fee_v1(erp_rma_restocking_fee_dto request)
        {
            try
            {
                return await _eclipseAPI.RmaUpdateRestockingFee(request);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_rma_dto> Put_Erp_Rma_Return_Location_v1(erp_rma_return_location_dto request)
        {
            try
            {
                return await _eclipseAPI.RmaUpdateReturnLocationForItems(request);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_rma_dto> Put_Erp_Rma_Return_Type_v1(erp_rma_return_type_dto request)
        {
            try
            {
                return await _eclipseAPI.RmaUpdateReturnTypes(request);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_rma_dto> Put_Erp_Rma_Salesrep_v1(erp_rma_salesrep_dto request)
        {
            try
            {
                return await _eclipseAPI.RmaUpdateSalesRep(request);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<erp_rma_dto> Put_Erp_Rma_Serial_Number_v1(erp_rma_serial_number_dto request)
        {
            try
            {
                return await _eclipseAPI.RmaUpdateSerialNumbers(request);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Task<erp_rma_dto> Post_Erp_Correction_v1(erp_rma_dto request)
        {
            throw new NotImplementedException();
        }

        public Task<erp_rma_dto> Post_Erp_Stockorder_v1(erp_rma_dto request)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
