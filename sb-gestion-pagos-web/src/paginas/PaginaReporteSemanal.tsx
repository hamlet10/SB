import { useCallback, useEffect, useState } from 'react';
import {
  Cargando,
  CampoSeleccion,
  CampoTexto,
  Mensaje,
  Tarjeta,
  describirError,
  formatearFecha,
  formatearMoneda,
} from '../componentes/Comunes';
import { servicioEmpleados, servicioReportes, servicioTiposEmpleado } from '../api/servicios';
import type {
  DefinicionTipoEmpleado,
  FiltroReporteSemanal,
  ReporteSemanal,
} from '../tipos/modelos';

const FILTRO_INICIAL: FiltroReporteSemanal = {
  fechaReferencia: '',
  departamento: '',
  estado: 'Activo',
  claveTipo: '',
};

const OPCIONES_ESTADO = [
  { valor: 'Activo', texto: 'Solo activos' },
  { valor: 'Inactivo', texto: 'Solo inactivos' },
];

/**
 * Reporte semanal de pagos (RF-06): muestra por cada empleado el detalle de su
 * calculo segun el tipo de contrato y permite exportarlo.
 */
export function PaginaReporteSemanal() {
  const [filtro, establecerFiltro] = useState<FiltroReporteSemanal>(FILTRO_INICIAL);
  const [reporte, establecerReporte] = useState<ReporteSemanal | null>(null);
  const [tipos, establecerTipos] = useState<DefinicionTipoEmpleado[]>([]);
  const [departamentos, establecerDepartamentos] = useState<string[]>([]);
  const [cargando, establecerCargando] = useState(true);
  const [exportando, establecerExportando] = useState(false);
  const [error, establecerError] = useState<{ texto: string; detalles: string[] } | null>(null);

  const generar = useCallback(async (filtroActual: FiltroReporteSemanal) => {
    establecerCargando(true);
    establecerError(null);

    try {
      const respuesta = await servicioReportes.generarSemanal(filtroActual);
      establecerReporte(respuesta);
    } catch (errorCapturado) {
      establecerError(describirError(errorCapturado));
    } finally {
      establecerCargando(false);
    }
  }, []);

  useEffect(() => {
    async function cargarCatalogos() {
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
    }

    void cargarCatalogos();
  }, []);

  useEffect(() => {
    void generar(filtro);
  }, [generar, filtro]);

  function actualizarFiltro(clave: keyof FiltroReporteSemanal, valor: string) {
    establecerFiltro((anterior) => ({ ...anterior, [clave]: valor }));
  }

  async function exportar() {
    establecerExportando(true);
    establecerError(null);

    try {
      await servicioReportes.exportarSemanal(filtro);
    } catch (errorCapturado) {
      establecerError(describirError(errorCapturado));
    } finally {
      establecerExportando(false);
    }
  }

  return (
    <>
      {error && <Mensaje tipo="error" texto={error.texto} detalles={error.detalles} />}

      <Tarjeta
        titulo="Parametros del reporte"
        descripcion="La semana se calcula de lunes a domingo a partir de la fecha de referencia."
      >
        <div className="barra-filtros">
          <CampoTexto
            etiqueta="Fecha de referencia"
            tipo="date"
            valor={filtro.fechaReferencia ?? ''}
            alCambiar={(valor) => actualizarFiltro('fechaReferencia', valor)}
            ayuda="Si se deja vacia se usa la semana actual."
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
              Restablecer
            </button>
          </div>
        </div>
      </Tarjeta>

      {cargando ? (
        <Cargando texto="Generando el reporte..." />
      ) : (
        reporte && (
          <>
            <Tarjeta
              titulo={`Semana del ${formatearFecha(reporte.fechaInicioSemana)} al ${formatearFecha(reporte.fechaFinSemana)}`}
              descripcion={`Generado el ${formatearFecha(reporte.fechaGeneracion)}.`}
              acciones={
                <button
                  type="button"
                  className="boton boton--acento"
                  onClick={exportar}
                  disabled={exportando || reporte.cantidadEmpleados === 0}
                >
                  {exportando ? 'Preparando archivo...' : 'Exportar reporte'}
                </button>
              }
            >
              <div className="rejilla-indicadores">
                <article className="indicador">
                  <div className="indicador__etiqueta">Empleados incluidos</div>
                  <div className="indicador__valor">{reporte.cantidadEmpleados}</div>
                </article>
                <article className="indicador">
                  <div className="indicador__etiqueta">Total general</div>
                  <div className="indicador__valor">{formatearMoneda(reporte.totalGeneral)}</div>
                </article>
                {reporte.resumenPorTipo.map((resumen) => (
                  <article className="indicador" key={resumen.claveTipo}>
                    <div className="indicador__etiqueta">{resumen.nombreTipo}</div>
                    <div className="indicador__valor">{formatearMoneda(resumen.totalPagado)}</div>
                    <div className="indicador__detalle">
                      {resumen.cantidadEmpleados} empleado(s)
                    </div>
                  </article>
                ))}
              </div>
            </Tarjeta>

            <Tarjeta
              titulo="Detalle por empleado"
              descripcion="Cada fila muestra como se compone el pago segun su tipo de contrato."
            >
              <div className="contenedor-tabla">
                <table className="tabla">
                  <thead>
                    <tr>
                      <th>Empleado</th>
                      <th>Seguro social</th>
                      <th>Departamento</th>
                      <th>Tipo de contrato</th>
                      <th>Detalle del calculo</th>
                      <th className="tabla__numero">Pago semanal</th>
                    </tr>
                  </thead>
                  <tbody>
                    {reporte.lineas.length > 0 ? (
                      reporte.lineas.map((linea) => (
                        <tr key={linea.identificadorEmpleado}>
                          <td>{linea.nombreCompleto}</td>
                          <td>{linea.numeroSeguroSocial}</td>
                          <td>{linea.departamento}</td>
                          <td>
                            <span className="etiqueta-tipo">{linea.nombreTipo}</span>
                          </td>
                          <td>
                            <ul className="desglose">
                              {linea.conceptosPago.map((concepto) => (
                                <li key={concepto.descripcion}>
                                  <span className="desglose__concepto">
                                    {concepto.descripcion}: {concepto.formula}
                                  </span>
                                  <span className="desglose__monto">
                                    {formatearMoneda(concepto.monto)}
                                  </span>
                                </li>
                              ))}
                            </ul>
                          </td>
                          <td className="tabla__numero">{formatearMoneda(linea.pagoSemanal)}</td>
                        </tr>
                      ))
                    ) : (
                      <tr>
                        <td className="tabla__vacia" colSpan={6}>
                          No hay empleados que cumplan los criterios seleccionados.
                        </td>
                      </tr>
                    )}
                  </tbody>
                  {reporte.lineas.length > 0 && (
                    <tfoot>
                      <tr>
                        <td colSpan={5} style={{ textAlign: 'right', fontWeight: 600 }}>
                          Total general
                        </td>
                        <td className="tabla__numero" style={{ fontWeight: 700 }}>
                          {formatearMoneda(reporte.totalGeneral)}
                        </td>
                      </tr>
                    </tfoot>
                  )}
                </table>
              </div>
            </Tarjeta>
          </>
        )
      )}
    </>
  );
}
