$modelname "models/test_model.mdl"
$body "Body" "reference.smd"
$surfaceprop "metal"

// glua:start hello(ply, value)
print("Hello from model", ply, value)
return true
// glua:end
