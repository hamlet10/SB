import { useCallback, useEffect, useState } from 'react';
import {
  Cargando,
  CampoSeleccion,
  CampoTexto,
  Mensaje,
  Tarjeta,
  VentanaModal,
  describirError,
} from '../componentes/Comunes';
import { servicioEntidadesGubernamentales } from '../api/servicios';
import { usarAutenticacion } from '../contextos/ContextoAutenticacion';
import type {
  CatalogosEntidades,
  EntidadGubernamental,
  FiltroEntidadesGubernamentales,
  ResultadoPaginado,
  SolicitudEntidadGubernamental,
} from '../tipos/modelos';

const TAMANO_PAGINA = 15;
const LONGITUD_MINIMA_TEXTO = 3;

const FILTRO_INICIAL: FiltroEntidadesGubernamentales = {
  nombre: '',
  categoria: '',
  poderDelEstado: '',
  sector: '',
  numeroPagina: 1,
  tamanoPagina: TAMANO_PAGINA,
};

const SOLICITUD_VACIA: SolicitudEntidadGubernamental = {
  nombre: '',
  categoria: '',
  poderDelEstado: '',
  sector: '',
};

const CATALOGOS_VACIOS: CatalogosEntidades = {
  categorias: [],
  poderesDelEstado: [],
  sectores: [],
};

/**
 * Mantenimiento de entidades gubernamentales (RF-07). Los datos residen en un
 * archivo de texto plano dentro del proyecto de la API.
 */
export function PaginaEntidadesGubernamentales() {
  const { esAdministrador } = usarAutenticacion();

  const [filtro, establecerFiltro] = useState<FiltroEntidadesGubernamentales>(FILTRO_INICIAL);
  const [resultado, establecerResultado] = useState<ResultadoPaginado<EntidadGubernamental> | null>(
    null,
  );
  const [catalogos, establecerCatalogos] = useState<CatalogosEntidades>(CATALOGOS_VACIOS);
  const [cargando, establecerCargando] = useState(true);
  const [guardando, establecerGuardando] = useState(false);
  const [error, establecerError] = useState<{ texto: string; detalles: string[] } | null>(null);
  const [aviso, establecerAviso] = useState<string | null>(null);

  const [entidadEnFormulario, establecerEntidadEnFormulario] = useState<EntidadGubernamental | null>(
    null,
  );
  const [formularioAbierto, establecerFormularioAbierto] = useState(false);
  const [datosFormulario, establecerDatosFormulario] =
    useState<SolicitudEntidadGubernamental>(SOLICITUD_VACIA);
  const [erroresFormulario, establecerErroresFormulario] = useState<Record<string, string>>({});
  const [entidadPorEliminar, establecerEntidadPorEliminar] = useState<EntidadGubernamental | null>(
    null,
  );

  const consultar = useCallback(async (filtroActual: FiltroEntidadesGubernamentales) => {
    establecerCargando(true);
    establecerError(null);

    try {
      const respuesta = await servicioEntidadesGubernamentales.listar(filtroActual);
      establecerResultado(respuesta);
    } catch (errorCapturado) {
      establecerError(describirError(errorCapturado));
    } finally {
      establecerCargando(false);
    }
  }, []);

  const recargarCatalogos = useCallback(async () => {
    try {
      establecerCatalogos(await servicioEntidadesGubernamentales.obtenerCatalogos());
    } catch (errorCapturado) {
      establecerError(describirError(errorCapturado));
    }
  }, []);

  useEffect(() => {
    void recargarCatalogos();
  }, [recargarCatalogos]);

  useEffect(() => {
    void consultar(filtro);
  }, [consultar, filtro]);

  function actualizarFiltro(clave: keyof FiltroEntidadesGubernamentales, valor: string) {
    establecerFiltro((anterior) => ({ ...anterior, [clave]: valor, numeroPagina: 1 }));
  }

  function abrirFormulario(entidad: EntidadGubernamental | null) {
    establecerEntidadEnFormulario(entidad);
    establecerDatosFormulario(
      entidad
        ? {
            nombre: entidad.nombre,
            categoria: entidad.categoria,
            poderDelEstado: entidad.poderDelEstado,
            sector: entidad.sector,
          }
        : SOLICITUD_VACIA,
    );
    establecerErroresFormulario({});
    establecerFormularioAbierto(true);
  }

  function validarFormulario(): Record<string, string> {
    const errores: Record<string, string> = {};

    (Object.keys(SOLICITUD_VACIA) as (keyof SolicitudEntidadGubernamental)[]).forEach((clave) => {
      if (datosFormulario[clave].trim().length < LONGITUD_MINIMA_TEXTO) {
        errores[clave] = 'Este dato es obligatorio y debe tener al menos 3 caracteres.';
      }
    });

    return errores;
  }

  async function guardarEntidad(evento: React.FormEvent) {
    evento.preventDefault();

    const errores = validarFormulario();
    establecerErroresFormulario(errores);

    if (Object.keys(errores).length > 0) {
      return;
    }

    establecerGuardando(true);
    establecerError(null);

    try {
      if (entidadEnFormulario) {
        await servicioEntidadesGubernamentales.actualizar(entidadEnFormulario.id, datosFormulario);
        establecerAviso('La entidad gubernamental fue actualizada.');
      } else {
        await servicioEntidadesGubernamentales.crear(datosFormulario);
        establecerAviso('La entidad gubernamental fue agregada al catalogo.');
      }

      establecerFormularioAbierto(false);
      await recargarCatalogos();
      await consultar(filtro);
    } catch (errorCapturado) {
      establecerError(describirError(errorCapturado));
    } finally {
      establecerGuardando(false);
    }
  }

  async function confirmarEliminacion() {
    if (!entidadPorEliminar) {
      return;
    }

    establecerGuardando(true);
    establecerError(null);

    try {
      await servicioEntidadesGubernamentales.eliminar(entidadPorEliminar.id);
      establecerAviso(`Se elimino la entidad ${entidadPorEliminar.nombre}.`);
      establecerEntidadPorEliminar(null);
      await consultar(filtro);
    } catch (errorCapturado) {
      establecerError(describirError(errorCapturado));
      establecerEntidadPorEliminar(null);
    } finally {
      establecerGuardando(false);
    }
  }

  const totalPaginas = resultado?.totalPaginas ?? 0;
  const paginaActual = filtro.numeroPagina ?? 1;

  return (
    <>
      {error && <Mensaje tipo="error" texto={error.texto} detalles={error.detalles} />}
      {aviso && <Mensaje tipo="exito" texto={aviso} />}

      <Tarjeta
        titulo="Filtros del catalogo"
        descripcion="Listado oficial de entidades gubernamentales de la Republica Dominicana."
        acciones={
          esAdministrador ? (
            <button type="button" className="boton boton--primario" onClick={() => abrirFormulario(null)}>
              Agregar entidad
            </button>
          ) : undefined
        }
      >
        <div className="barra-filtros">
          <CampoTexto
            etiqueta="Nombre"
            valor={filtro.nombre ?? ''}
            alCambiar={(valor) => actualizarFiltro('nombre', valor)}
            marcador="Escriba parte del nombre"
          />
          <CampoSeleccion
            etiqueta="Categoria"
            valor={filtro.categoria ?? ''}
            alCambiar={(valor) => actualizarFiltro('categoria', valor)}
            opciones={catalogos.categorias.map((categoria) => ({
              valor: categoria,
              texto: categoria,
            }))}
            textoVacio="Todas"
          />
          <CampoSeleccion
            etiqueta="Poder del estado"
            valor={filtro.poderDelEstado ?? ''}
            alCambiar={(valor) => actualizarFiltro('poderDelEstado', valor)}
            opciones={catalogos.poderesDelEstado.map((poder) => ({ valor: poder, texto: poder }))}
            textoVacio="Todos"
          />
          <CampoSeleccion
            etiqueta="Sector"
            valor={filtro.sector ?? ''}
            alCambiar={(valor) => actualizarFiltro('sector', valor)}
            opciones={catalogos.sectores.map((sector) => ({ valor: sector, texto: sector }))}
            textoVacio="Todos"
          />
          <div className="barra-filtros__acciones">
            <button
              type="button"
              className="boton boton--secundario"
              onClick={() => establecerFiltro(FILTRO_INICIAL)}
            >
              Limpiar filtros
            </button>
          </div>
        </div>
      </Tarjeta>

      <Tarjeta
        titulo="Entidades registradas"
        descripcion={
          resultado ? `${resultado.totalRegistros} entidad(es) en el catalogo.` : 'Consultando.'
        }
      >
        {cargando ? (
          <Cargando />
        ) : (
          <>
            <div className="contenedor-tabla">
              <table className="tabla">
                <thead>
                  <tr>
                    <th>Nombre</th>
                    <th>Categoria</th>
                    <th>Poder del estado</th>
                    <th>Sector</th>
                    {esAdministrador && <th aria-label="Acciones" />}
                  </tr>
                </thead>
                <tbody>
                  {resultado && resultado.elementos.length > 0 ? (
                    resultado.elementos.map((entidad) => (
                      <tr key={entidad.id}>
                        <td>{entidad.nombre}</td>
                        <td>{entidad.categoria}</td>
                        <td>{entidad.poderDelEstado}</td>
                        <td>{entidad.sector}</td>
                        {esAdministrador && (
                          <td>
                            <div className="tabla__acciones">
                              <button
                                type="button"
                                className="boton boton--secundario"
                                onClick={() => abrirFormulario(entidad)}
                              >
                                Editar
                              </button>
                              <button
                                type="button"
                                className="boton boton--peligro"
                                onClick={() => establecerEntidadPorEliminar(entidad)}
                              >
                                Eliminar
                              </button>
                            </div>
                          </td>
                        )}
                      </tr>
                    ))
                  ) : (
                    <tr>
                      <td className="tabla__vacia" colSpan={esAdministrador ? 5 : 4}>
                        No se encontraron entidades con los criterios indicados.
                      </td>
                    </tr>
                  )}
                </tbody>
              </table>
            </div>

            {totalPaginas > 1 && (
              <div className="paginacion">
                <span className="paginacion__resumen">
                  Pagina {paginaActual} de {totalPaginas}
                </span>
                <div className="grupo-botones">
                  <button
                    type="button"
                    className="boton boton--secundario"
                    disabled={paginaActual <= 1}
                    onClick={() =>
                      establecerFiltro((anterior) => ({
                        ...anterior,
                        numeroPagina: paginaActual - 1,
                      }))
                    }
                  >
                    Anterior
                  </button>
                  <button
                    type="button"
                    className="boton boton--secundario"
                    disabled={paginaActual >= totalPaginas}
                    onClick={() =>
                      establecerFiltro((anterior) => ({
                        ...anterior,
                        numeroPagina: paginaActual + 1,
                      }))
                    }
                  >
                    Siguiente
                  </button>
                </div>
              </div>
            )}
          </>
        )}
      </Tarjeta>

      {formularioAbierto && (
        <VentanaModal
          titulo={entidadEnFormulario ? 'Editar entidad gubernamental' : 'Agregar entidad gubernamental'}
          descripcion="Los cambios se guardan en el archivo de texto plano del proyecto."
          alCerrar={() => establecerFormularioAbierto(false)}
        >
          <form onSubmit={guardarEntidad} noValidate>
            <div className="rejilla-campos">
              <CampoTexto
                etiqueta="Nombre"
                valor={datosFormulario.nombre}
                alCambiar={(valor) =>
                  establecerDatosFormulario((anterior) => ({ ...anterior, nombre: valor }))
                }
                requerido
                error={erroresFormulario.nombre}
              />
              <CampoTexto
                etiqueta="Categoria"
                valor={datosFormulario.categoria}
                alCambiar={(valor) =>
                  establecerDatosFormulario((anterior) => ({ ...anterior, categoria: valor }))
                }
                requerido
                error={erroresFormulario.categoria}
              />
              <CampoTexto
                etiqueta="Poder del estado"
                valor={datosFormulario.poderDelEstado}
                alCambiar={(valor) =>
                  establecerDatosFormulario((anterior) => ({ ...anterior, poderDelEstado: valor }))
                }
                requerido
                error={erroresFormulario.poderDelEstado}
              />
              <CampoTexto
                etiqueta="Sector"
                valor={datosFormulario.sector}
                alCambiar={(valor) =>
                  establecerDatosFormulario((anterior) => ({ ...anterior, sector: valor }))
                }
                requerido
                error={erroresFormulario.sector}
              />
            </div>

            <div className="grupo-botones grupo-botones--derecha" style={{ marginTop: '22px' }}>
              <button
                type="button"
                className="boton boton--secundario"
                onClick={() => establecerFormularioAbierto(false)}
              >
                Cancelar
              </button>
              <button type="submit" className="boton boton--primario" disabled={guardando}>
                {guardando ? 'Guardando...' : 'Guardar'}
              </button>
            </div>
          </form>
        </VentanaModal>
      )}

      {entidadPorEliminar && (
        <VentanaModal
          titulo="Confirmar eliminacion"
          descripcion={`Se eliminara la entidad ${entidadPorEliminar.nombre} del catalogo.`}
          alCerrar={() => establecerEntidadPorEliminar(null)}
        >
          <div className="grupo-botones grupo-botones--derecha">
            <button
              type="button"
              className="boton boton--secundario"
              onClick={() => establecerEntidadPorEliminar(null)}
            >
              Cancelar
            </button>
            <button
              type="button"
              className="boton boton--acento"
              disabled={guardando}
              onClick={confirmarEliminacion}
            >
              Eliminar entidad
            </button>
          </div>
        </VentanaModal>
      )}
    </>
  );
}
