import {Route, Routes} from "react-router-dom";
import Homepage from "./Homepage";
import Login from "./account/login";
import NewAccount from "./account/newAccount";
import NotFound from "./NotFound"

function App(){
    return(
        <Routes>
            <Route path="/login" element={<Login/>}/>
            <Route path="/account" element={<NewAccount/>}/>
            <Route path="/404" element={<NotFound />} />
            <Route path="/*" element={<Homepage />} />
        </Routes>
    );
}

export default App;