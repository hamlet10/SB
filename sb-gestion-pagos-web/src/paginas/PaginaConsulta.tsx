import { useCallback, useEffect, useState } from 'react';
import {
  Cargando,
  CampoSeleccion,
  CampoTexto,
  EtiquetaEstado,
  Mensaje,
  Tarjeta,
  VentanaModal,
  describirError,
  formatearMoneda,
} from '../componentes/Comunes';
import { FormularioEmpleado } from '../componentes/FormularioEmpleado';
import { servicioEmpleados, servicioTiposEmpleado } from '../api/servicios';
import { usarAutenticacion } from '../contextos/ContextoAutenticacion';
import type {
  DefinicionTipoEmpleado,
  Empleado,
  FiltroEmpleados,
  ResultadoPaginado,
  SolicitudEmpleado,
} from '../tipos/modelos';

const TAMANO_PAGINA = 10;

const FILTRO_INICIAL: FiltroEmpleados = {
  nombre: '',
  departamento: '',
  estado: '',
  claveTipo: '',
  numeroPagina: 1,
  tamanoPagina: TAMANO_PAGINA,
};

const OPCIONES_ESTADO = [
  { valor: 'Activo', texto: 'Activo' },
  { valor: 'Inactivo', texto: 'Inactivo' },
];

/**
 * Pantalla de consulta de la maqueta: listado de empleados con los filtros por
 * nombre, departamento y estado (RF-04) y las acciones de edicion y baja (RF-01).
 */
export function PaginaConsulta() {
  const { esAdministrador } = usarAutenticacion();

  const [filtro, establecerFiltro] = useState<FiltroEmpleados>(FILTRO_INICIAL);
  const [resultado, establecerResultado] = useState<ResultadoPaginado<Empleado> | null>(null);
  const [tipos, establecerTipos] = useState<DefinicionTipoEmpleado[]>([]);
  const [departamentos, establecerDepartamentos] = useState<string[]>([]);
  const [cargando, establecerCargando] = useState(true);
  const [guardando, establecerGuardando] = useState(false);
  const [error, establecerError] = useState<{ texto: string; detalles: string[] } | null>(null);
  const [aviso, establecerAviso] = useState<string | null>(null);
  const [empleadoEnEdicion, establecerEmpleadoEnEdicion] = useState<Empleado | null>(null);
  const [empleadoPorEliminar, establecerEmpleadoPorEliminar] = useState<Empleado | null>(null);
  const [filaExpandida, establecerFilaExpandida] = useState<number | null>(null);

  const consultar = useCallback(async (filtroActual: FiltroEmpleados) => {
    establecerCargando(true);
    establecerError(null);

    try {
      const respuesta = await servicioEmpleados.listar(filtroActual);
      establecerResultado(respuesta);
    } catch (errorCapturado) {
      establecerError(describirError(errorCapturado));
    } finally {
      establecerCargando(false);
    }
  }, []);

  const recargarCatalogos = useCallback(async () => {
    try {
      const [tiposObtenidos, departamentosObtenidos] = await Promise.all([
        servicioTiposEmpleado.listar(),
        servicioEmpleados.listarDepartamentos(),
      ]);
      establecerTipos(tiposObtenidos);
      establecerDepartamentos(departamentosObtenidos);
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

  function actualizarFiltro(clave: keyof FiltroEmpleados, valor: string) {
    establecerFiltro((anterior) => ({ ...anterior, [clave]: valor, numeroPagina: 1 }));
  }

  function irAPagina(numeroPagina: number) {
    establecerFiltro((anterior) => ({ ...anterior, numeroPagina }));
  }

  async function guardarEdicion(solicitud: SolicitudEmpleado) {
    if (!empleadoEnEdicion) {
      return;
    }

    establecerGuardando(true);
    establecerError(null);

    try {
      await servicioEmpleados.actualizar(empleadoEnEdicion.id, solicitud);
      establecerEmpleadoEnEdicion(null);
      establecerAviso('El empleado fue actualizado y su pago semanal se recalculo.');
      await recargarCatalogos();
      await consultar(filtro);
    } catch (errorCapturado) {
      establecerError(describirError(errorCapturado));
    } finally {
      establecerGuardando(false);
    }
  }

  async function confirmarEliminacion() {
    if (!empleadoPorEliminar) {
      return;
    }

    establecerGuardando(true);
    establecerError(null);

    try {
      await servicioEmpleados.eliminar(empleadoPorEliminar.id);
      establecerAviso(`Se elimino el registro de ${empleadoPorEliminar.nombreCompleto}.`);
      establecerEmpleadoPorEliminar(null);
      await consultar(filtro);
    } catch (errorCapturado) {
      establecerError(describirError(errorCapturado));
      establecerEmpleadoPorEliminar(null);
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
        titulo="Filtros de busqueda"
        descripcion="Combine los criterios para localizar registros especificos."
      >
        <div className="barra-filtros">
          <CampoTexto
            etiqueta="Nombre o apellido"
            valor={filtro.nombre ?? ''}
            alCambiar={(valor) => actualizarFiltro('nombre', valor)}
            marcador="Escriba parte del nombre"
          />
          <CampoSeleccion
            etiqueta="Departamento"
            valor={filtro.departamento ?? ''}
            alCambiar={(valor) => actualizarFiltro('departamento', valor)}
            opciones={departamentos.map((departamento) => ({
              valor: departamento,
              texto: departamento,
            }))}
            textoVacio="Todos"
          />
          <CampoSeleccion
            etiqueta="Estado"
            valor={filtro.estado ?? ''}
            alCambiar={(valor) => actualizarFiltro('estado', valor)}
            opciones={OPCIONES_ESTADO}
            textoVacio="Todos"
          />
          <CampoSeleccion
            etiqueta="Tipo de contrato"
            valor={filtro.claveTipo ?? ''}
            alCambiar={(valor) => actualizarFiltro('claveTipo', valor)}
            opciones={tipos.map((tipo) => ({ valor: tipo.claveTipo, texto: tipo.nombre }))}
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
        titulo="Empleados registrados"
        descripcion={
          resultado
            ? `${resultado.totalRegistros} registro(s) encontrado(s).`
            : 'Consultando registros.'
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
                    <th>Empleado</th>
                    <th>Seguro social</th>
                    <th>Departamento</th>
                    <th>Tipo de contrato</th>
                    <th>Estado</th>
                    <th className="tabla__numero">Pago semanal</th>
                    <th aria-label="Acciones" />
                  </tr>
                </thead>
                <tbody>
                  {resultado && resultado.elementos.length > 0 ? (
                    resultado.elementos.flatMap((empleado) => [
                      <tr key={empleado.id}>
                        <td>{empleado.nombreCompleto}</td>
                        <td>{empleado.numeroSeguroSocial}</td>
                        <td>{empleado.departamento}</td>
                        <td>
                          <span className="etiqueta-tipo">{empleado.nombreTipo}</span>
                        </td>
                        <td>
                          <EtiquetaEstado estado={empleado.estado} />
                        </td>
                        <td className="tabla__numero">{formatearMoneda(empleado.pagoSemanal)}</td>
                        <td>
                          <div className="tabla__acciones">
                            <button
                              type="button"
                              className="boton boton--secundario"
                              aria-expanded={filaExpandida === empleado.id}
                              onClick={() =>
                                establecerFilaExpandida(
                                  filaExpandida === empleado.id ? null : empleado.id,
                                )
                              }
                            >
                              {filaExpandida === empleado.id ? 'Ocultar detalle' : 'Ver detalle'}
                            </button>
                            {esAdministrador && (
                              <>
                                <button
                                  type="button"
                                  className="boton boton--secundario"
                                  onClick={() => establecerEmpleadoEnEdicion(empleado)}
                                >
                                  Editar
                                </button>
                                <button
                                  type="button"
                                  className="boton boton--peligro"
                                  onClick={() => establecerEmpleadoPorEliminar(empleado)}
                                >
                                  Eliminar
                                </button>
                              </>
                            )}
                          </div>
                        </td>
                      </tr>,
                      filaExpandida === empleado.id ? (
                        <tr key={`${empleado.id}-detalle`} className="tabla__fila-detalle">
                          <td colSpan={7}>
                            <strong>Detalle del calculo ({empleado.nombreTipo})</strong>
                            <ul className="desglose">
                              {empleado.conceptosPago.map((concepto) => (
                                <li key={concepto.descripcion}>
                                  <span className="desglose__concepto">
                                    {concepto.descripcion}: {concepto.formula}
                                  </span>
                                  <span className="desglose__monto">
                                    {formatearMoneda(concepto.monto)}
                                  </span>
                                </li>
                              ))}
                              <li>
                                <span className="desglose__concepto">
                                  <strong>Total del pago semanal</strong>
                                </span>
                                <span className="desglose__monto">
                                  <strong>{formatearMoneda(empleado.pagoSemanal)}</strong>
                                </span>
                              </li>
                            </ul>
                          </td>
                        </tr>
                      ) : null,
                    ])
                  ) : (
                    <tr>
                      <td className="tabla__vacia" colSpan={7}>
                        No se encontraron empleados con los criterios indicados.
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
                    onClick={() => irAPagina(paginaActual - 1)}
                  >
                    Anterior
                  </button>
                  <button
                    type="button"
                    className="boton boton--secundario"
                    disabled={paginaActual >= totalPaginas}
                    onClick={() => irAPagina(paginaActual + 1)}
                  >
                    Siguiente
                  </button>
                </div>
              </div>
            )}
          </>
        )}
      </Tarjeta>

      {empleadoEnEdicion && (
        <VentanaModal
          titulo={`Editar a ${empleadoEnEdicion.nombreCompleto}`}
          descripcion="Al guardar, el pago semanal se recalcula con los nuevos datos."
          alCerrar={() => establecerEmpleadoEnEdicion(null)}
        >
          <FormularioEmpleado
            tipos={tipos}
            departamentosSugeridos={departamentos}
            empleadoExistente={empleadoEnEdicion}
            textoBotonGuardar="Guardar cambios"
            guardando={guardando}
            alGuardar={guardarEdicion}
            alCancelar={() => establecerEmpleadoEnEdicion(null)}
          />
        </VentanaModal>
      )}

      {empleadoPorEliminar && (
        <VentanaModal
          titulo="Confirmar eliminacion"
          descripcion={`Se eliminara de forma permanente el registro de ${empleadoPorEliminar.nombreCompleto}.`}
          alCerrar={() => establecerEmpleadoPorEliminar(null)}
        >
          <div className="grupo-botones grupo-botones--derecha">
            <button
              type="button"
              className="boton boton--secundario"
              onClick={() => establecerEmpleadoPorEliminar(null)}
            >
              Cancelar
            </button>
            <button
              type="button"
              className="boton boton--acento"
              disabled={guardando}
              onClick={confirmarEliminacion}
            >
              Eliminar registro
            </button>
          </div>
        </VentanaModal>
      )}
    </>
  );
}
