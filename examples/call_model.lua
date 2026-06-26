local ok = GLuaModel.Call("models/test_model.mdl", "hello", LocalPlayer(), 123)
print("Model function returned", ok)
