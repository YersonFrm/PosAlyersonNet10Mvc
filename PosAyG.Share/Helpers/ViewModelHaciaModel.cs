using AutoMapper;
using Microsoft.AspNetCore.Identity;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Enums;
using PosAyG.Share.Helpers;
using PosAyG.Share.Ventas;
using PosAyG.Share.Ventas.Cotizaciones;
using PosAyG.Share.Ventas.Movimientos;
using PosAyG.Share.Ventas.Ventas;
using PosAyG.Share.ViewsModels;
using PosAyG.Share.ViewsModels.Admin;
using PosAyG.Share.ViewsModels.Admin.RolesViewModels;
using PosAyG.Share.ViewsModels.Admin.UsuariosViewModels;
using PosAyG.Share.ViewsModels.Inventario;
using PosAyG.Share.ViewsModels.Ventas.Ventas;
using PuntodeVentaAlyersonMVCNetCore10.Areas.Admin.Models._4.__ViewsModels;

namespace PosAyG.Share.Extensiones;

public class ViewModelHaciaModel : Profile
{
    public ViewModelHaciaModel()
    {
        CreateMap<Clientes, ClientesViewModel>()
            .ReverseMap();

        CreateMap<Productos, ProductosViewModel>()
            .ForMember(dest => dest.NombreCategoria, opt => opt.MapFrom(db => db.Categoria.Nombre))
            .ForMember(dest => dest.NombreProveedor, opt => opt.MapFrom(db => db.Proveedor.RazonSocial))
            .ForMember(dest => dest.CategoriaPadreId, opt => opt.MapFrom(db => db.Categoria.PadreId))
            .ForMember(dest => dest.Imagenes, opt => opt.MapFrom(db => db.Imagenes))
            .ForMember(d => d.ProveedorNombre, o => o.MapFrom(s => s.Proveedor.RazonSocial))
            .ForMember(d => d.CategoriaNombre, o => o.MapFrom(s => s.Categoria.Nombre));

        CreateMap<ProductoImagenes, ProductoImagenViewModel>()
            .ReverseMap();


        CreateMap<ProductosViewModel, Productos>()
            .ForMember(dest => dest.ProductoSucursales, opt => opt.Ignore());

        CreateMap<ProductoSucursales, ProductoSucursalesViewModel>()
            .ForMember(dest => dest.NombreProducto,
                opt => opt.MapFrom(db => db.Producto!.Nombre))
            .ForMember(dest => dest.NombreSucursal,
                opt => opt.MapFrom(db => db.Sucursal!.Nombre))
            .ForMember(dest => dest.NombreCategoria,
                opt => opt.MapFrom(db => db.Producto!.Categoria.Nombre))
            .ForMember(dest => dest.NombreProveedor,
                opt => opt.MapFrom(db => db.Producto!.Proveedor.RazonSocial))
            .ForMember(dest => dest.PrecioVenta,
                opt => opt.MapFrom(db => db.Producto!.PrecioVenta))
            .ForMember(dest => dest.PrecioCompra,
                opt => opt.MapFrom(db => db.Producto!.PrecioCompra))
            .ForMember(dest => dest.CodigoBarras,
                opt => opt.MapFrom(db => db.Producto!.CodigoBarras))
            .ForMember(dest => dest.TieneDescuento,
                opt => opt.MapFrom(db => db.Descuentos.Any(
                    d => d.Estado && d.FechaExpiracion > DateTime.Now)))
            .ForMember(dest => dest.Itbis, opt => opt.MapFrom(db => db.Producto!.Itbis))

            .ReverseMap()
               .ForMember(dest => dest.Sucursal, opt => opt.Ignore())
               .ForMember(dest => dest.Producto!, opt => opt.Ignore())
               .ForMember(dest => dest.Descuentos, opt => opt.Ignore());


        CreateMap<Proveedores, ProveedoresViewModel>()
            .ReverseMap();

        CreateMap<Categorias, CategoriasViewModel>()
            .ForMember(dest => dest.NombrePadre, opt => opt.MapFrom(db => db.Padre.Nombre))
            .ReverseMap()
            .ForMember(dest => dest.Padre, opt => opt.Ignore());


        CreateMap<DetalleEntradaMercancia, DetalleEntradaMercanciaViewModel>()
         .ForMember(dest => dest.NombreProducto, opt => opt.MapFrom(db => db.Producto!.Nombre))
         .ReverseMap()
         .ForMember(dest => dest.Producto!, opt => opt.Ignore());

        CreateMap<EntradasMercancias, EntradaMercanciaViewModel>()
          .ForMember(dest => dest.NombreUsuario, opt => opt.MapFrom(db => db.Usuario.NombreCompleto))
          .ForMember(dest => dest.NombreProveedor, opt => opt.MapFrom(db => db.Proveedor.RazonSocial))
          .ForMember(dest => dest.NombreSucursal, opt => opt.MapFrom(db => db.Sucursal.Nombre))
          .ReverseMap()
          .ForMember(dest => dest.Usuario, opt => opt.Ignore())
          .ForMember(dest => dest.Proveedor, opt => opt.Ignore())
          .ForMember(dest => dest.Sucursal, opt => opt.Ignore());

        CreateMap<Sucursales, SucursalesViewModel>()
            .ForMember(dest => dest.Logo, opt => opt.Ignore());

        CreateMap<Usuarios, MiPerfilViewModel>()
        .ForMember(dest => dest.Telefono, opt => opt.MapFrom(db => db.PhoneNumber))
        .ReverseMap();

        #region ADMIN
        CreateMap<Roles, RolesViewModel>()
            .ReverseMap();

        CreateMap<Roles, RolesClaimsViewModel>()
            .ReverseMap();

        CreateMap<Usuarios, CrearUsuarioViewModel>()
            .ReverseMap();

        CreateMap<Usuarios, UsuariosViewModel>()
            .ForMember(dest => dest.Nombre, opt => opt.MapFrom(db => db.NombreCompleto))
            .ReverseMap();

        CreateMap<Roles, SelectListItem>()
          .ForMember(dest => dest.Text, opt => opt.MapFrom(db => db.Name))
          .ForMember(dest => dest.Value, opt => opt.MapFrom(db => db.Id));

        CreateMap<Usuarios, EditarUsuarioViewModel>()
              .ForMember(dest => dest.Telefono, opt => opt.MapFrom(db => db.PhoneNumber))
             .ForMember(dest => dest.RolId, opt => opt.MapFrom(db => db.Roles.FirstOrDefault() != null ? db.Roles.FirstOrDefault().Id : Guid.Empty))
             .ForMember(dest => dest.SucursalesAsignadas, opt => opt.Ignore())
             .ForMember(dest => dest.PermisosEspeciales, opt => opt.Ignore())
             .ForMember(dest => dest.Roles, opt => opt.Ignore())
             .ForMember(dest => dest.ListaSucursales, opt => opt.Ignore())
             .ReverseMap()
             .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(db => db.Telefono));
             //.ForMember(dest => dest.Email, opt => opt.MapFrom(db => db.Email))

        CreateMap<IdentityRoleClaim<Guid>, RolesClaimsViewModel>()
            .ReverseMap();

        CreateMap<SucursalesViewModel, Sucursales>()
            .ForMember(dest => dest.Logo, opt => opt.Ignore()) // ← se maneja manualmente
            .ForMember(dest => dest.ActualizadoEn, opt => opt.Ignore());


        CreateMap<Sucursales, SucursalesViewModel>()
            .ForMember(dest => dest.Logo, opt => opt.Ignore())
            .ForMember(dest => dest.LogoBase64,
                opt => opt.MapFrom(db => db.Logo != null
                    ? Convert.ToBase64String(db.Logo) : null));
        CreateMap<SucursalesViewModel, Sucursales>()
            .ForMember(dest => dest.Logo, opt => opt.Ignore())
            .ForMember(dest => dest.ActualizadoEn, opt => opt.Ignore())
            .ForMember(dest => dest.CreadoEn, opt => opt.Ignore());

        CreateMap<Auditoria, AuditoriaDetalleViewModel>();

        #endregion

        #region VENTEAS

        CreateMap<Caja, CajasViewModel>()
            .ReverseMap();

        CreateMap<CortesCajas, CajasCortesViewModel>()
            .ReverseMap();

        CreateMap<Caja, CajaSucursalViewModel>()
           .ReverseMap();

        CreateMap<Venta, VentasViewModel>()
             .ForMember(dest => dest.CajaId,
                opt => opt.MapFrom(db => db.Caja.Id))
            //.ForMember(dest => dest.NombreCaja,
            //    opt => opt.MapFrom(db => db.Caja.Nombre))
            .ForMember(dest => dest.NombreSucursal,
                opt => opt.MapFrom(db => db.Sucursal.Nombre ?? "SIN SUCURSAL"))
            //.ForMember(dest => dest.NombreUsuario,
            //    opt => opt.MapFrom(db => db.Cajero.NombreCompleto))
            .ForMember(dest => dest.NombreCliente,
                opt => opt.MapFrom(db => db.Cliente != null ? db.Cliente.Nombre : null))
            //.ForMember(dest => dest.Cantidad,
            //    opt => opt.MapFrom(db => db.DetalleVentas.Count()))
            //.ForMember(dest => dest.RncCedulaCliente,
            //    opt => opt.MapFrom(db => db.Cliente != null ? db.Cliente.RncCedula : null))
            .ForMember(dest => dest.MetodoPago,
                opt => opt.MapFrom(db => db.MetodoPago))
            //.ForMember(dest => dest.Estado,
            //    opt => opt.MapFrom(db => db.Estado.ToString()))
            //.ForMember(dest => dest.Cambio,
            //    opt => opt.MapFrom(db => db.MontoEfectivo > 0
            //        ? Math.Max(0, db.MontoEfectivo - db.Total) : 0))
         .ReverseMap();

        CreateMap<Caja, CajasAbiertasViewModel>()
            .ForMember(dest => dest.NombreCajero,
                opt => opt.MapFrom(db => db.Usuario.NombreCompleto))
            .ForMember(dest => dest.NombreSucursal,
                opt => opt.MapFrom(db => db.Sucursal.Nombre));

        CreateMap<Descuentos, DescuentosViewModel>()
            .ForMember(dest => dest.NombreProducto,
                opt => opt.MapFrom(db => db.ProductoSucursal.Producto!.Nombre))
            .ForMember(dest => dest.PrecioVenta,
                opt => opt.MapFrom(db => db.ProductoSucursal.Producto!.PrecioVenta))
            .ForMember(dest => dest.Tipo,
                opt => opt.MapFrom(db => db.Tipo.ToString()));

        CreateMap<DescuentosViewModel, Descuentos>()
            .ForMember(dest => dest.Tipo,
                opt => opt.MapFrom(src => src.Tipo))
            .ForMember(dest => dest.CreadoEn,
                opt => opt.Ignore());

        CreateMap<MovimientosCajas, MovimientosCajaViewModel>()
            .ForMember(dest => dest.NombreCaja,
                opt => opt.MapFrom(db => db.Caja.Nombre))
            .ForMember(dest => dest.NombreUsuario,
                opt => opt.MapFrom(db => db.Usuario.NombreCompleto))
            .ForMember(dest => dest.NombreSucursal,
                opt => opt.MapFrom(db => db.Caja.Sucursal.Nombre))
            .ForMember(dest => dest.Tipo,
                opt => opt.MapFrom(db => db.Tipo.ToString()));


        CreateMap<ProductoSucursales, ProductosVentasViewModel>()
             .ForMember(dest => dest.Id, opt => opt.MapFrom(db => db.Id))
             .ForMember(dest => dest.ProductoSucursalId, opt => opt.MapFrom(db => db.Id))
             .ForMember(dest => dest.ProductoId, opt => opt.MapFrom(db => db.Producto!.Id))
             .ForMember(dest => dest.CodigoBarras, opt => opt.MapFrom(db => db.Producto!.CodigoBarras))
             .ForMember(dest => dest.Nombre, opt => opt.MapFrom(db => db.Producto!.Nombre))
             .ForMember(dest => dest.PrecioVenta, opt => opt.MapFrom(db => db.Producto!.PrecioVenta))
             .ForMember(dest => dest.PrecioOriginal, opt => opt.MapFrom(db => db.Producto!.PrecioVenta))
             .ForMember(dest => dest.StockActual, opt => opt.MapFrom(db => db.StockActual))
             .ForMember(dest => dest.UnidadMedida, opt => opt.MapFrom(db => db.Producto!.UnidadMedida))
             .ForMember(dest => dest.NombreCategoria, opt => opt.MapFrom(db => db.Producto!.Categoria.Nombre ?? ""))
             .ForMember(dest => dest.TieneDescuento, opt => opt.MapFrom(db => false));


        CreateMap<Cotizaciones, CotizacionesViewModel>()
            .ForMember(dest => dest.NombreCliente, opt => opt.MapFrom(db => db.Cliente.Nombre))
            .ForMember(dest => dest.NombreSucursal, opt => opt.MapFrom(db => db.Sucursal.Nombre))
            .ForMember(dest => dest.NombreVendedor, opt => opt.MapFrom(db => db.Vendedor.NombreCompleto))
            .ForMember(dest => dest.Estado, opt => opt.MapFrom(db => db.Estado.ToString()))
            .ForMember(dest => dest.FolioVentaConvertida, opt => opt.MapFrom(db => db.Venta != null ? db.Venta.Folio : null))
            .ForMember(dest => dest.Detalles, opt => opt.MapFrom(db => db.Detalles));

        CreateMap<DetalleCotizaciones, DetalleCotizacionesViewModel>()
            .ReverseMap();

        CreateMap<CotizacionesViewModel, Cotizaciones>()
            .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => Enum.Parse<CotizacionesEstadoEnum>(src.Estado)))
            .ForMember(dest => dest.Detalles, opt => opt.Ignore()) // ← se maneja manualmente en el servicio
            .ForMember(dest => dest.Folio, opt => opt.Ignore())    // ← se genera en el servicio
            .ForMember(dest => dest.VendedorId, opt => opt.Ignore()) // ← se asigna desde sesión
            .ForMember(dest => dest.VentaId, opt => opt.Ignore());
        #endregion


    }


}