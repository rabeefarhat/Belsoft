# API conventions

Every endpoint in Belsoft follows these rules. A change to a rule is made here first, then in the code.

**The one idea:** URLs name things, verbs say what to do, status codes say what happened.

## 1. URLs

- Start with `/api`.
- Use plural nouns: `/api/orders`, one item is `/api/orders/42`.
- Use lower case, with hyphens between words: `/api/order-reports`.
- Nest one level at most: `/api/orders/42/lines`.
- Put filters in the query string: `/api/orders?status=paid`.
- Write an action as a noun below its resource: `POST /api/orders/42/submission`, not `/submit`.
- Never put personal data, passwords or tokens in a URL. URLs end up in logs and in the browser history.

Exception: a caller has exactly one set of preferences, so `/api/preferences` has no id.

## 2. Verbs

| Verb | Use | Repeating it is harmless |
|---|---|---|
| GET | Read. Never changes anything | yes |
| POST | Create something, or start an action | no |
| PUT | Replace the whole resource | yes |
| DELETE | Remove the resource | yes |

- The server chooses the id of a new resource.
- For PUT, the id in the URL decides. An id in the body is ignored.
- PATCH is not used until a client needs it.

## 3. Status codes

| Code | We use it when |
|---|---|
| 200 | A read worked. An empty list is also 200 |
| 201 | Something was created. The `Location` header points to it |
| 202 | We accepted work that is finished later |
| 204 | A change worked and there is nothing to send back |
| 400 | The request is malformed or has invalid values. We do not use 422 |
| 401 | We do not know who is calling |
| 403 | We know the caller, and the caller may not do this |
| 404 | This resource does not exist |
| 405 | The address exists, but not with this verb |
| 409 | The request conflicts with the current state |
| 412 | The resource changed since the client read it |
| 415 | The body is not JSON |
| 429 | Too many requests |
| 500 | We made a mistake. The answer contains no internal details |
| 503 | We are not ready or overloaded |

- An error never travels with a 2xx code.
- The second DELETE of the same resource answers 404. The state is the same after both.

## 4. Headers and format

- Request and response bodies are JSON. A request with a body sends `Content-Type: application/json`.
- Property names are written in camelCase: `customerName`.

## 5. Cookies

- Every cookie is `HttpOnly` and `Secure`, and sets `SameSite` explicitly.
- A cookie value is input from outside and is checked like any other input.

## 6. Decided in later lessons

- Error format and error codes: L04
- Paging, filtering and sorting: L16
- Versions, and safe repeats of POST: L27