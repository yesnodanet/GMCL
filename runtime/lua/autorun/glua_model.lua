GLuaModel = GLuaModel or {}

local cache = GLuaModel._cache or {}
GLuaModel._cache = cache

local function get_child(tbl, key)
    if not istable(tbl) then return nil end
    return tbl[key] or tbl[string.lower(key)] or tbl[string.upper(key)]
end

local function sorted_chunk_keys(chunk_count)
    local keys = {}

    for index = 1, chunk_count do
        keys[#keys + 1] = string.format("chunk_%03d", index)
    end

    return keys
end

local function read_source(entry, model_path, function_name)
    local chunk_count = tonumber(get_child(entry, "chunk_count") or 0) or 0
    if chunk_count <= 0 then
        error(string.format("GLuaModel: function '%s' in '%s' has no chunks", function_name, model_path), 0)
    end

    local encoded = {}
    for _, key in ipairs(sorted_chunk_keys(chunk_count)) do
        local chunk = get_child(entry, key)
        if not isstring(chunk) then
            error(string.format("GLuaModel: missing chunk '%s' for '%s' in '%s'", key, function_name, model_path), 0)
        end

        encoded[#encoded + 1] = chunk
    end

    local source = util.Base64Decode(table.concat(encoded, ""))
    if not isstring(source) then
        error(string.format("GLuaModel: failed to decode '%s' in '%s'", function_name, model_path), 0)
    end

    return source
end

local function compile_entry(model_path, lookup_name, entry)
    local public_name = get_child(entry, "name") or lookup_name
    local source = read_source(entry, model_path, public_name)
    local compiled = CompileString(source, string.format("gluamdl/%s/%s", model_path, public_name), false)

    if isstring(compiled) then
        error(compiled, 0)
    end

    local ok, fn = pcall(compiled)
    if not ok then
        error(fn, 0)
    end

    if not isfunction(fn) then
        error(string.format("GLuaModel: '%s' in '%s' did not return a function", public_name, model_path), 0)
    end

    return public_name, fn
end

function GLuaModel.Load(model_path)
    if cache[model_path] then
        return cache[model_path]
    end

    local info = util.GetModelInfo(model_path)
    if not istable(info) or not isstring(info.ModelKeyValues) or info.ModelKeyValues == "" then
        error(string.format("GLuaModel: model '%s' has no ModelKeyValues", model_path), 0)
    end

    local parsed = util.KeyValuesToTable(info.ModelKeyValues)
    local root = get_child(parsed, "gluamdl")
    if not istable(root) then
        error(string.format("GLuaModel: model '%s' has no gluamdl block", model_path), 0)
    end

    local functions = get_child(root, "functions")
    if not istable(functions) then
        error(string.format("GLuaModel: model '%s' has no gluamdl functions", model_path), 0)
    end

    local loaded = {}
    for lookup_name, entry in pairs(functions) do
        if istable(entry) then
            local public_name, fn = compile_entry(model_path, lookup_name, entry)
            loaded[public_name] = fn
            loaded[string.lower(public_name)] = fn
        end
    end

    cache[model_path] = loaded
    return loaded
end

function GLuaModel.Call(model_path, function_name, ...)
    local loaded = GLuaModel.Load(model_path)
    local fn = loaded[function_name] or loaded[string.lower(function_name)]

    if not isfunction(fn) then
        error(string.format("GLuaModel: function '%s' was not found in '%s'", function_name, model_path), 0)
    end

    return fn(...)
end

function GLuaModel.ClearCache(model_path)
    if model_path then
        cache[model_path] = nil
        return
    end

    table.Empty(cache)
end
