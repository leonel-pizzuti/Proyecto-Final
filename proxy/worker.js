const GEMINI_URL =
  "https://generativelanguage.googleapis.com/v1beta/openai/chat/completions";

export default {
  async fetch(request, env) {
    const url = new URL(request.url);
    const cors = obtenerCors(request, env);

    if (request.method === "OPTIONS") {
      if (!cors) {
        return new Response("Origen no permitido", { status: 403 });
      }

      return new Response(null, { status: 204, headers: cors });
    }

    if (request.method === "GET" && url.pathname === "/health") {
      return respuestaJson({ ok: true }, 200, cors);
    }

    if (request.method !== "POST" || url.pathname !== "/api/trivia") {
      return respuestaJson({ error: "No encontrado" }, 404, cors);
    }

    if (!cors) {
      return new Response("Origen no permitido", { status: 403 });
    }

    if (!env.GEMINI_API_KEY) {
      return respuestaJson(
        { error: "Falta configurar GEMINI_API_KEY" },
        500,
        cors
      );
    }

    let payload;

    try {
      payload = await request.json();
    } catch {
      return respuestaJson({ error: "JSON inválido" }, 400, cors);
    }

    if (
      !payload ||
      !Array.isArray(payload.messages) ||
      payload.messages.length === 0
    ) {
      return respuestaJson({ error: "Falta messages" }, 400, cors);
    }

    payload.model = env.GEMINI_MODEL || "gemini-3.1-flash-lite";
    payload.stream = false;
    payload.max_tokens = Math.min(Number(payload.max_tokens) || 8000, 8192);

    let upstream;

    try {
      upstream = await fetch(GEMINI_URL, {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
          Authorization: `Bearer ${env.GEMINI_API_KEY}`,
        },
        body: JSON.stringify(payload),
      });
    } catch {
      return respuestaJson(
        { error: "No se pudo contactar a Gemini" },
        502,
        cors
      );
    }

    const texto = await upstream.text();

    return new Response(texto, {
      status: upstream.status,
      headers: {
        ...cors,
        "Content-Type":
          upstream.headers.get("Content-Type") ||
          "application/json; charset=utf-8",
        "Cache-Control": "no-store",
      },
    });
  },
};

function obtenerCors(request, env) {
  const origen = request.headers.get("Origin");

  if (!origen) {
    return {};
  }

  const permitidos = (env.ALLOWED_ORIGINS || "*")
    .split(",")
    .map((valor) => valor.trim())
    .filter(Boolean);

  if (!permitidos.includes("*") && !permitidos.includes(origen)) {
    return null;
  }

  return {
    "Access-Control-Allow-Origin": permitidos.includes("*") ? "*" : origen,
    "Access-Control-Allow-Methods": "GET, POST, OPTIONS",
    "Access-Control-Allow-Headers": "Content-Type, Authorization",
    "Access-Control-Max-Age": "86400",
    Vary: "Origin",
  };
}

function respuestaJson(cuerpo, estado, cors) {
  return new Response(JSON.stringify(cuerpo), {
    status: estado,
    headers: {
      ...(cors || {}),
      "Content-Type": "application/json; charset=utf-8",
      "Cache-Control": "no-store",
    },
  });
}
